using System.IO;
using System.Text.RegularExpressions;
using DevelopmentEssentials.Extensions.CS;
using JetBrains.Annotations;
using UnityEngine;

namespace DevelopmentEssentials.Extensions.Unity {

    public static class RichTextExtensions {
#if UNITY_EDITOR
        /// <returns>&lt;color=<see cref="ToHex"/>&gt;str&lt;/color&gt;</returns>
        [Pure]
        public static string Colored(this string source, Color color, bool condition = true) => condition ? source.Tag("color", $"={color.ToHex()}") : source;

        [Pure]
        public static string Colored(this string source, System.Drawing.Color color, bool condition = true) => condition ? source.Tag("color", $"={color.ToHex()}") : source;

        /// <returns>&lt;color=<see cref="ToHex"/>&gt;str&lt;/color&gt;</returns>
        [Pure]
        public static string Colored(this string source, Color? color) => color.HasValue ? source.Tag("color", $"={color.Value.ToHex()}") : source;

        [Pure]
        public static string Colored(this string source, System.Drawing.Color? color) => color.HasValue ? source.Tag("color", $"={color.Value.ToHex()}") : source;

        [Pure]
        public static string Recolored(this string source, Color color) {
#if UNITY_EDITOR // why?
            return source.Decolored().Colored(color);
#else
            return source;
#endif
        }

        [Pure]
        public static string Recolored(this string source, System.Drawing.Color color) {
#if UNITY_EDITOR // why?
            return source.Decolored().Colored(color);
#else
            return source;
#endif
        }

        [Pure]
        public static string Link([NotNull] this string source, string path, string line) =>
            source.Link(path, int.TryParse(line, out int ln) ? ln : 0);

        [Pure]
        public static string Link([NotNull] this string source, string path = null, int line = 0) =>
            source == null
                ? null
                : source.Tag("a", $" href=\"{path ?? source}\" line=\"{line}\"");

        [Pure]
        public static string Size(this string source, int size) => source.Tag("size", $"={size}");

        [Pure]
        public static string Bold(this string source, bool condition = true) => condition ? source.Tag("b") : source;

        /// <returns>&lt;<paramref name="tag"/><paramref name="setting"/>&gt;str&lt;/<paramref name="tag"/>&gt;</returns>
        [Pure]
        private static string Tag(this string source, string tag, string setting = null) {
#if UNITY_EDITOR
            return source.IsNullOrWhiteSpace()
                ? source
                : $"<{tag}{setting.OtherIfNull()}>{source.Replace("\n", $"</{tag}>\n<{tag}{setting.OtherIfNull()}>")}</{tag}>";
#else
            return source;
#endif
        }

        /// Formats the <paramref name="source"/> by replacing all locally accessible paths with hyperlinks
        [Pure]
        public static string LinkPaths([CanBeNull] this string source) {
            if (source.IsNullOrWhiteSpace())
                return source;

            foreach (Match m in source.ExtractFilesPaths()) {
                string fullMatch = m.Value;
                string prefix    = m.Groups[1].Value;
                string rootDir   = m.Groups[2].Value;
                string remainder = m.Groups[3].Value;
                string extension = m.Groups[4].Value;
                string line      = m.Groups[5].Value;
                string path      = prefix + rootDir + remainder + extension;
                string link      = path.Link(path, line);
                string replaced  = fullMatch.Replace(path, link);
                source = source.Replace(fullMatch, replaced);
            }

            return source;
        }
#else
        // Builds: no rich text. Signatures mirror the editor ones exactly so calling code compiles everywhere.
        [Pure] public static string Colored(this string source, Color color, bool condition = true)                => source;
        [Pure] public static string Colored(this string source, System.Drawing.Color color, bool condition = true) => source;
        [Pure] public static string Colored(this string source, Color? color)                                      => source;
        [Pure] public static string Colored(this string source, System.Drawing.Color? color)                       => source;
        [Pure] public static string Recolored(this string source, Color color)                                     => source;
        [Pure] public static string Recolored(this string source, System.Drawing.Color color)                      => source;
        [Pure] public static string Link([NotNull] this string source, string path, string line)                  => source;
        [Pure] public static string Link([NotNull] this string source, string path = null, int line = 0)          => source;
        [Pure] public static string Size(this string source, int size)                                             => source;
        [Pure] public static string Bold(this string source, bool condition = true)                                => source;
        [Pure] public static string LinkPaths([CanBeNull] this string source)                                      => source;
#endif

        [Pure]
        public static string Decolored(this string source) {
#if UNITY_EDITOR
            return source == null ? null : Regex.Replace(Regex.Replace(source, "<color=.*?>", string.Empty), "</color>", string.Empty);
#else
            return source;
#endif
        }

        [Pure]
        public static string Unformatted(this string source) {
#if UNITY_EDITOR
            return source == null ? null : Regex.Replace(source, "<.*?>", string.Empty);
#else
            return source;
#endif
        }
    }

}