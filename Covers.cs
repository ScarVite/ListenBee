using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace MusicBeePlugin
{
    // Discord can't show local (embedded) artwork, so the cover is looked up online by artist + album.
    internal static class Covers
    {
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };

        // shortcut: cache lives for one MusicBee session; persist it to disk if iTunes starts rate-limiting.
        private static readonly ConcurrentDictionary<string, Task<string>> Cache = new ConcurrentDictionary<string, Task<string>>();

        public static Task<string> Find(string artist, string album)
        {
            if (string.IsNullOrWhiteSpace(album))
            {
                return Task.FromResult<string>(null);
            }

            var key = artist + "\0" + album;
            return Cache.GetOrAdd(key, _ => Lookup(key, artist, album));
        }

        private static async Task<string> Lookup(string key, string artist, string album)
        {
            try
            {
                var url = "https://itunes.apple.com/search?media=music&entity=album&limit=25&term="
                    + Uri.EscapeDataString(artist + " " + album);
                var json = JObject.Parse(await Http.GetStringAsync(url).ConfigureAwait(false));
                var hit = (json["results"] as JArray)?.FirstOrDefault(r =>
                    Text.SameTitle((string)r["collectionName"], album) && Text.SameTitle((string)r["artistName"], artist));

                return ((string)hit?["artworkUrl100"])?.Replace("100x100bb", "600x600bb");
            }
            catch (Exception)
            {
                Cache.TryRemove(key, out _); // offline or rate-limited: try again on the next track of this album
                return null;
            }
        }
    }
}
