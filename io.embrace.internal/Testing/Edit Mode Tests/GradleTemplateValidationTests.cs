using System.IO;
using EmbraceSDK.EditorView;
using EmbraceSDK.Validators;
using NUnit.Framework;
using UnityEditor.Build;

namespace EmbraceSDK.Tests
{
    public class GradleTemplateValidationTests
    {
        private const string ValidBase =
            "buildscript {\n" +
            "    repositories {\n        google()\n        mavenCentral()\n    }\n" +
            "    dependencies {\n        classpath \"io.embrace:embrace-swazzler:7.5.2\"\n    }\n" +
            "}\n" +
            "allprojects {\n    repositories {\n        maven { url 'https://example.com/repo' }\n        mavenCentral()\n    }\n}\n";
        private const string ValidLauncher = "apply plugin: 'com.android.application'\napply plugin: 'embrace-swazzler'\n";
        private const string ValidProperties = "android.useAndroidX=true\nandroid.enableJetifier=true\n";
        private const string ValidSettings = "pluginManagement {\n    repositories {\n        mavenCentral()\n    }\n}\n";

        private string _dir;
        private string BasePath => Path.Combine(_dir, "baseProjectTemplate.gradle");
        private string LauncherPath => Path.Combine(_dir, "launcherTemplate.gradle");
        private string PropertiesPath => Path.Combine(_dir, "gradleTemplate.properties");
        private string SettingsPath => Path.Combine(_dir, "settingsTemplate.gradle");

        [SetUp]
        public void SetUp()
        {
            _dir = Path.Combine(Path.GetTempPath(), "EmbraceGradleTemplateTests");
            Directory.CreateDirectory(_dir);
            File.WriteAllText(BasePath, ValidBase);
            File.WriteAllText(LauncherPath, ValidLauncher);
            File.WriteAllText(PropertiesPath, ValidProperties);
            File.WriteAllText(SettingsPath, ValidSettings);
        }

        [TearDown]
        public void TearDown()
        {
            Directory.Delete(_dir, true);
        }

        private void Validate() =>
            EmbraceGradleUtility.ValidateGradleTemplates(BasePath, LauncherPath, PropertiesPath, SettingsPath);

        [Test]
        public void ValidTemplates_DoNotThrow()
        {
            Assert.DoesNotThrow(Validate);
        }

        [Test]
        public void MissingBaseTemplate_Throws()
        {
            File.Delete(BasePath);
            var e = Assert.Throws<BuildFailedException>(Validate);
            StringAssert.Contains("baseProjectTemplate.gradle not found", e.Message);
        }

        [Test]
        public void MissingSwazzlerClasspath_Throws()
        {
            File.WriteAllText(BasePath, ValidBase.Replace("classpath \"io.embrace:embrace-swazzler:7.5.2\"", ""));
            var e = Assert.Throws<BuildFailedException>(Validate);
            StringAssert.Contains("io.embrace:embrace-swazzler", e.Message);
        }

        [Test]
        public void MissingLauncherTemplate_Throws()
        {
            File.Delete(LauncherPath);
            var e = Assert.Throws<BuildFailedException>(Validate);
            StringAssert.Contains("launcherTemplate.gradle not found", e.Message);
        }

        [Test]
        public void CommentedOutSwazzlerPlugin_Throws()
        {
            File.WriteAllText(LauncherPath, "apply plugin: 'com.android.application'\n// apply plugin: 'embrace-swazzler'\n");
            var e = Assert.Throws<BuildFailedException>(Validate);
            StringAssert.Contains("apply plugin: 'embrace-swazzler'", e.Message);
        }

        [Test]
        public void MissingPropertiesTemplate_OnlyWarns()
        {
            File.Delete(PropertiesPath);
            Assert.DoesNotThrow(Validate);
        }

        [Test]
        public void LauncherValidator_AcceptsDoubleQuotesAndPluginsBlock()
        {
            File.WriteAllText(LauncherPath, "apply plugin: \"embrace-swazzler\"\n");
            Assert.IsTrue(AndroidLauncherTemplateValidator.Validate(LauncherPath));

            File.WriteAllText(LauncherPath, "plugins {\n    id 'io.embrace.swazzler'\n}\n");
            Assert.IsTrue(AndroidLauncherTemplateValidator.Validate(LauncherPath));
        }

        [Test]
        public void GetRepositoriesBlocks_HandlesNestedBraces()
        {
            var blocks = GradleTextUtil.GetRepositoriesBlocks(GradleTextUtil.StripComments(ValidBase));
            Assert.AreEqual(2, blocks.Count);
            StringAssert.Contains("maven { url 'https://example.com/repo' }", blocks[1]);
            StringAssert.Contains("mavenCentral()", blocks[1]);
        }
    }
}
