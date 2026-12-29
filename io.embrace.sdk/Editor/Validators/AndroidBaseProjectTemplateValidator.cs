using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace EmbraceSDK.Validators
{
    public static class AndroidBaseProjectTemplateValidator
    {
        private static Regex dependenciesRegex = new Regex(@"dependencies\s*{([^}]*?)}");
        private static Regex classpathRegex = new Regex(@"classpath\s*[""|']io.embrace:embrace-swazzler:\d+.\d+.\d+[""|']");
        

        public static bool Validate(string filepath)
        {
            var fileText = File.ReadAllText(filepath);
            
            var dependenciesMatches = dependenciesRegex.Matches(fileText);

            return dependenciesMatches.Count > 0 && 
                   dependenciesMatches.Any(match => classpathRegex.Match(match.ToString()).Success);
        }
    }
}