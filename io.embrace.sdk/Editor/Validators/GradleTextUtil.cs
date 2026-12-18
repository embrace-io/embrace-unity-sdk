using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace EmbraceSDK.Validators
{
    /// <summary>
    /// Lightweight helpers for inspecting Gradle template text without a full Groovy parser.
    /// </summary>
    internal static class GradleTextUtil
    {
        private static readonly Regex BlockCommentRegex = new Regex(@"/\*.*?\*/", RegexOptions.Singleline);
        private static readonly Regex LineCommentRegex = new Regex(@"(?<!:)//.*$", RegexOptions.Multiline);
        private static readonly Regex RepositoriesRegex = new Regex(@"\brepositories\s*\{");

        /// <summary>
        /// Removes block and line comments. "//" preceded by ':' is kept so URLs like https://... survive.
        /// </summary>
        public static string StripComments(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return LineCommentRegex.Replace(BlockCommentRegex.Replace(text, string.Empty), string.Empty);
        }

        /// <summary>
        /// Returns the body of every <c>repositories { ... }</c> block, matching nested braces.
        /// </summary>
        public static List<string> GetRepositoriesBlocks(string text)
        {
            var blocks = new List<string>();
            foreach (Match match in RepositoriesRegex.Matches(text))
            {
                int start = match.Index + match.Length;
                int depth = 1;
                int i = start;
                for (; i < text.Length && depth > 0; i++)
                {
                    if (text[i] == '{') depth++;
                    else if (text[i] == '}') depth--;
                }

                if (depth == 0)
                {
                    blocks.Add(text.Substring(start, i - start - 1));
                }
            }
            return blocks;
        }
    }
}
