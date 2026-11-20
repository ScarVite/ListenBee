using System;
using System.Text.RegularExpressions;

namespace MusicBeePlugin
{
    internal static class Text
    {
        private static readonly char[] Separators = " \t-–—|•·,:/".ToCharArray();
        private static readonly Regex NonKey = new Regex(@"\(.*?\)|\[.*?\]|[^\p{L}\p{N}]");

        // Makes a rendered template valid for Discord: no dangling separators, 2..128 chars.
        public static string Fit(string s)
        {
            s = s?.Trim(Separators);
            if (string.IsNullOrEmpty(s))
            {
                return null;
            }

            if (s.Length == 1)
            {
                return s + "​"; // Discord rejects texts shorter than 2 chars
            }

            if (s.Length > 128)
            {
                var cut = char.IsHighSurrogate(s[126]) ? 126 : 127;
                s = s.Substring(0, cut) + "…";
            }

            return s;
        }

        // Discord only accepts absolute http(s) links up to 256 chars; anything else is dropped.
        public static string Url(string s)
        {
            return Uri.TryCreate(s?.Trim(), UriKind.Absolute, out var u)
                && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps)
                && u.AbsoluteUri.Length <= 256
                    ? u.AbsoluteUri
                    : null;
        }

        // Loose title match that ignores case, punctuation and "(Deluxe Edition)"-style suffixes.
        public static bool SameTitle(string found, string wanted)
        {
            var a = Key(found);
            var b = Key(wanted);
            if (b.Length == 0)
            {
                return true; // nothing to compare against, e.g. a missing artist tag
            }

            return a == b || (Math.Min(a.Length, b.Length) >= 4 && (a.Contains(b) || b.Contains(a)));
        }

        private static string Key(string s) => NonKey.Replace((s ?? "").ToLowerInvariant(), "");
    }
}
