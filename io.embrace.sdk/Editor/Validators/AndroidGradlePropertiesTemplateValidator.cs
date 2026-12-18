using System.IO;
using System.Text.RegularExpressions;

namespace EmbraceSDK.Validators
{
    public static class AndroidGradlePropertiesTemplateValidator
    {
        private static readonly Regex androidXRegex = new Regex(@"^\s*android\.useAndroidX\s*=\s*true\s*$", RegexOptions.Multiline);
        private static readonly Regex jetifierRegex = new Regex(@"^\s*android\.enableJetifier\s*=\s*true\s*$", RegexOptions.Multiline);

        public static (bool foundAndroidX, bool foundJetifier) Validate(string filepath)
        {
            var fileText = File.ReadAllText(filepath);
            return (androidXRegex.IsMatch(fileText), jetifierRegex.IsMatch(fileText));
        }
    }
}
