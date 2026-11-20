using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DiscordRPC;

namespace MusicBeePlugin
{
    // Builds the Discord "Listening to" activity from the playing track.
    public partial class Plugin
    {
        private const string LogoAsset = "logo";
        private const string PauseAsset = "pause";
        private const int SeekToleranceSeconds = 3;

        private static readonly Regex Placeholder = new Regex(@"\[(\w+)\]");

        private DateTime sentStartUtc; // start timestamp of the last presence sent; default = nothing to track
        private int version;

        private bool Seeked()
        {
            if (sentStartUtc == default || mb.Player_GetPlayState() != PlayState.Playing)
            {
                return false;
            }

            var actualStart = DateTime.UtcNow.AddMilliseconds(-mb.Player_GetPosition());
            return Math.Abs((actualStart - sentStartUtc).TotalSeconds) > SeekToleranceSeconds;
        }

        // Caller holds sync.
        private void UpdatePresence()
        {
            if (discord == null)
            {
                return;
            }

            var sent = ++version; // invalidates cover lookups still pending for an older update
            sentStartUtc = default;
            var playState = mb.Player_GetPlayState();
            if (playState != PlayState.Playing && !(playState == PlayState.Paused && settings.ShowWhenPaused))
            {
                discord.ClearPresence();
                return;
            }

            var presence = new RichPresence
            {
                Type = ActivityType.Listening,
                StatusDisplay = settings.StatusDisplay,
                Details = Text.Fit(Render(settings.Details)),
                State = Text.Fit(Render(settings.State)),
                DetailsUrl = Text.Url(Render(settings.DetailsUrl, Uri.EscapeDataString)),
                Assets = new Assets
                {
                    LargeImageKey = LogoAsset,
                    LargeImageText = Text.Fit(Render(settings.LargeText)),
                },
            };

            if (playState == PlayState.Playing)
            {
                // start + end makes Discord draw a progress bar on "Listening" activities
                var start = DateTime.UtcNow.AddMilliseconds(-mb.Player_GetPosition());
                var duration = mb.NowPlaying_GetDuration();
                presence.Timestamps = duration > 0 ? new Timestamps(start, start.AddMilliseconds(duration)) : new Timestamps(start);
                sentStartUtc = start;
            }
            else
            {
                presence.Assets.SmallImageKey = PauseAsset;
                presence.Assets.SmallImageText = "Paused";
            }

            var cover = settings.ShowCovers
                ? Covers.Find(mb.NowPlaying_GetFileTag(MetaDataType.AlbumArtist), mb.NowPlaying_GetFileTag(MetaDataType.Album))
                : Task.FromResult<string>(null);

            if (cover.IsCompleted)
            {
                presence.Assets.LargeImageKey = cover.Result ?? LogoAsset;
                discord.SetPresence(presence);
                return;
            }

            // Show the track right away, swap in the cover once the lookup finishes.
            discord.SetPresence(presence);
            cover.ContinueWith(t =>
            {
                lock (sync)
                {
                    if (t.Result != null && sent == version && discord != null)
                    {
                        presence.Assets.LargeImageKey = t.Result;
                        discord.SetPresence(presence);
                    }
                }
            }, TaskScheduler.Default);
        }

        // Replaces [TagName] placeholders with the playing track's MusicBee tags and file properties.
        private string Render(string template, Func<string, string> encode = null)
        {
            return Placeholder.Replace(template ?? "", m =>
            {
                var value = Tag(m.Groups[1].Value);
                if (value == null)
                {
                    return m.Value; // unknown placeholder stays visible so typos are easy to spot
                }

                return encode == null ? value : encode(value);
            });
        }

        private string Tag(string name)
        {
            if (char.IsDigit(name[0]))
            {
                return null; // Enum.TryParse would accept raw numbers
            }

            if (Enum.TryParse(name, true, out MetaDataType tag))
            {
                return mb.NowPlaying_GetFileTag(tag) ?? "";
            }

            if (Enum.TryParse(name, true, out FilePropertyType property))
            {
                return mb.NowPlaying_GetFileProperty(property) ?? "";
            }

            return null;
        }
    }
}
