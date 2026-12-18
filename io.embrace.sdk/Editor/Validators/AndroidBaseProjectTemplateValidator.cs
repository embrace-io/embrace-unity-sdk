using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace EmbraceSDK.Validators
{
    public static class AndroidBaseProjectTemplateValidator
    {
        private static readonly Regex classpathRegex = new Regex(@"classpath\s*\(?\s*[""']io\.embrace:embrace-swazzler:[^""']+[""']");
        private static readonly Regex bugshakeRegex = new Regex(@"classpath\s*\(?\s*[""']io\.embrace:embrace-bug-shake-gradle-plugin:[^""']+[""']");

        private static bool HasPluginClasspath(string fileText)
        {
            #if EMBRACE_ENABLE_BUGSHAKE_FORM
            return bugshakeRegex.IsMatch(fileText);
            #else
            return classpathRegex.IsMatch(fileText);
            #endif
        }

        #if UNITY_2022_2_OR_NEWER
        /// <summary>
        /// Returns true if the template declares the Embrace Gradle plugin classpath.
        /// Repositories are declared in settingsTemplate.gradle on 2022.2+ (see AndroidSettingsTemplateValidator).
        /// </summary>
        public static bool Validate(string filepath)
        {
            return HasPluginClasspath(GradleTextUtil.StripComments(File.ReadAllText(filepath)));
        }
        #else
        /// <summary>
        /// Returns whether the template declares the Embrace Gradle plugin classpath, and whether every
        /// repositories block includes mavenCentral().
        /// </summary>
        public static (bool foundImport, bool allRepositoriesValid) Validate(string filepath)
        {
            var fileText = GradleTextUtil.StripComments(File.ReadAllText(filepath));
            var blocks = GradleTextUtil.GetRepositoriesBlocks(fileText);
            var allRepositoriesValid = blocks.Count > 0 && blocks.All(block => block.Contains("mavenCentral()"));
            return (HasPluginClasspath(fileText), allRepositoriesValid);
        }
        #endif
    }
}
