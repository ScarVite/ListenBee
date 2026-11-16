using System;
using System.IO;
using DiscordRPC;
using Newtonsoft.Json;

namespace MusicBeePlugin
{
    internal sealed class Settings
    {
        // DiscordBee's public Discord app: named "MusicBee" and has "logo" and "pause" image assets.
        public const string DefaultAppId = "409394531948298250";

        public string AppId { get; set; } = DefaultAppId;
        public string Details { get; set; } = "[TrackTitle]";
        public string State { get; set; } = "[Artist]";
        public string LargeText { get; set; } = "[Album]";
        public string DetailsUrl { get; set; } = "https://www.youtube.com/results?search_query=[Artist]+[TrackTitle]";
        public StatusDisplayType StatusDisplay { get; set; } = StatusDisplayType.Details;
        public bool ShowCovers { get; set; } = true;
        public bool ShowWhenPaused { get; set; }

        public static Settings Load(string file)
        {
            try
            {
                return JsonConvert.DeserializeObject<Settings>(File.ReadAllText(file)) ?? new Settings();
            }
            catch (Exception)
            {
                return new Settings(); // first start or unreadable file: defaults
            }
        }

        public void Save(string file) => File.WriteAllText(file, JsonConvert.SerializeObject(this, Formatting.Indented));
    }
}
