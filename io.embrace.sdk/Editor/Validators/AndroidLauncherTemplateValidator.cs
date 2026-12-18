using System.IO;
using System.Text.RegularExpressions;

namespace EmbraceSDK.Validators
{
    public static class AndroidLauncherTemplateValidator
    {
        // Matches `apply plugin: 'embrace-swazzler'` or `id 'io.embrace.swazzler'` (single or double quotes).
        private static readonly Regex swazzlerPluginRegex = new Regex(
            @"(apply\s+plugin\s*:\s*|\bid\s*\(?\s*)[""'](embrace-swazzler|io\.embrace\.swazzler)[""']");

        public static bool Validate(string filepath)
        {
            var fileText = GradleTextUtil.StripComments(File.ReadAllText(filepath));
            return swazzlerPluginRegex.IsMatch(fileText);
        }
    }
}
