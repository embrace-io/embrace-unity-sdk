using System.IO;
using System.Linq;

namespace EmbraceSDK.Validators
{
    #if UNITY_2022_2_OR_NEWER
    public static class AndroidSettingsTemplateValidator
    {
        /// <summary>
        /// Returns true if the template declares at least one repositories block and all of them include mavenCentral().
        /// </summary>
        public static bool Validate(string filepath)
        {
            var blocks = GradleTextUtil.GetRepositoriesBlocks(GradleTextUtil.StripComments(File.ReadAllText(filepath)));
            return blocks.Count > 0 && blocks.All(block => block.Contains("mavenCentral()"));
        }
    }
    #endif
}
