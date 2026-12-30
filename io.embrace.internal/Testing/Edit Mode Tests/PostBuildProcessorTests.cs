using System.Collections.Generic;
using System.IO;
using System.Linq;
using EmbraceSDK.EditorView;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.TestTools;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Object = UnityEngine.Object;
using System;
using System.Text.RegularExpressions;
#if UNITY_IOS || UNITY_TVOS
using UnityEditor.iOS.Xcode;
#endif

namespace EmbraceSDK.Tests
{
    /// <summary>
    /// Unit tests for the EmbracePostBuildProcessor.cs
    /// </summary>
    public class PostBuildProcessorTests
    {
#if UNITY_ANDROID
        [Test]
        // <summary>
        // Test if the regex catches the data we need.
        // </summary>
        public void TestEmbraceCustomSymbolsRegex() {
            var testWithNewlines = @"embrace {
                customSymbolsDirectory.set(""/test/path"")
            }";

            var match = Regex.Match(testWithNewlines, EmbracePostBuildProcessor.EMBRACE_CUSTOM_SYMBOLS_PATTERN);

            Assert.IsTrue(match.Success);
            Assert.AreEqual(match.Groups["path"].Value, "/test/path");            
        }
        /// <summary>
        /// Test if config fields which override default values are included in the output json.
        /// Override values are based on our public Android SDK documentation.
        /// </summary>
        [Test]
        public void TestOverrideAndroidConfigFields()
        {
            // NOTE: The android config json file is structured such that there are three root level objects: "app_id", "api_token", and "sdk_config".
            // The majority of overrides are contained within nested objects of the sdk_config object.  In order to include these nested objects
            // their fields must contain an override value.

            // Instantiate an Android Config and set default values.
            var androidConfig = ScriptableObject.CreateInstance<AndroidConfiguration>();
            androidConfig.SetDefaults();

            // Set the 2 required root fields which are always included.
            androidConfig.AppId = TestHelper.AppId;
            androidConfig.SymbolUploadApiToken = TestHelper.ApiToken;

            // Determine how many root fields are included by default.
            // Should be 3:
            //   1. root property "app_id"
            //   2. root property "api_token"
            //   3. root property "ndk_enabled"
            var defaultConfigJson = JsonConvert.SerializeObject(androidConfig, new JsonSerializerSettings { ContractResolver = new SDKConfigContractResolver() });
            var defaultConfigJObject = JObject.Parse(defaultConfigJson);
            var defaultRootProperties = defaultConfigJObject.Properties().Select(p => p.Name).ToList();
            defaultRootProperties.Sort();

            // TODO: This should be 3 instead of 4 once we are not forcing
            // sdk_config to be included. See SdkConfig#ShouldSerialize comment.
            Assert.AreEqual(
                new List<string>() { "api_token", "app_id", "ndk_enabled", "sdk_config" },
                defaultRootProperties
            );

            // Override 3 nested properties in the "sdk_config" object of type boolean, int, string, and List<T> respectively.
            androidConfig.sdk_config.app.report_disk_usage = false;
            androidConfig.sdk_config.session.max_session_seconds = 10;
            androidConfig.sdk_config.networking.track_id_header = "test-header";
            androidConfig.sdk_config.networking.disabled_url_patterns = new List<string>() { "test.com" };

            var overrideConfigJson = JsonConvert.SerializeObject(androidConfig, new JsonSerializerSettings { ContractResolver = new SDKConfigContractResolver() });
            var overrideConfigJObject = JObject.Parse(overrideConfigJson);
            var overrideNestedProperties = overrideConfigJObject["sdk_config"].Children().Select(t => t.Path).ToList();
            overrideNestedProperties.Sort();

            Assert.AreEqual(
                new List<string>() { "sdk_config.app", "sdk_config.networking", "sdk_config.session" },
                overrideNestedProperties
            );

            // Clear all nested overrides. Root nodes should be 3 ("app_id", "api_token", and "ndk_enabled").
            androidConfig.sdk_config.app.report_disk_usage = true;
            androidConfig.sdk_config.session.max_session_seconds = 0;
            androidConfig.sdk_config.networking.track_id_header = string.Empty;
            androidConfig.sdk_config.networking.disabled_url_patterns.Clear();

            overrideConfigJson = JsonConvert.SerializeObject(androidConfig, new JsonSerializerSettings { ContractResolver = new SDKConfigContractResolver() });
            overrideConfigJObject = JObject.Parse(overrideConfigJson);
            var overrideRootProperties = overrideConfigJObject.Properties().Select(p => p.Name).ToList();
            overrideRootProperties.Sort();

            // TODO: This should be 3 instead of 4 once we are not forcing
            // sdk_config to be included. See SdkConfig#ShouldSerialize comment.
            Assert.AreEqual(
                new List<string>() { "api_token", "app_id", "ndk_enabled", "sdk_config" },
                overrideRootProperties
            );

            //cleanup
            Object.DestroyImmediate(androidConfig);
        }

        /// <summary>
        /// Test if OnPostGenerateGradleAndroidProject() builds the embrace-config.json correctly.
        /// </summary>
        [Test, Order(2)]
        public void GenerateGradleTest()
        {
            var androidConfig = AssetDatabaseUtil.LoadConfiguration<AndroidConfiguration>(ensureNotNull: false);
            var testConfig = Resources.Load<AndroidConfiguration>("TestConfigurations/TestAndroidConfiguration");

            Assert.NotNull(androidConfig);

            TestHelper.ConfigBackup(androidConfig);
            TestHelper.CopyConfig(testConfig, androidConfig);

            string embraceConfigString =
                JsonConvert.SerializeObject(
                    androidConfig,
                    Formatting.Indented,
                    new JsonSerializerSettings
                    {
                        ContractResolver = new SDKConfigContractResolver()
                    }
                );

            DirectoryInfo tempDirectory = Directory.CreateDirectory(AssetDatabaseUtil.ProjectDirectory + "/TempBuild");
            DirectoryInfo tempMainDirectory = Directory.CreateDirectory(tempDirectory.FullName + "/launcher/src/main");
            File.WriteAllText(tempMainDirectory.FullName + "/embrace-config.json", "");

            EmbracePostBuildProcessor.WriteEmbraceConfig(tempDirectory.FullName);

            string builtEmbraceConfigString = File.ReadAllText(tempDirectory.FullName + "/launcher/src/main/embrace-config.json");
            Assert.AreEqual(embraceConfigString, builtEmbraceConfigString);

            TestGradleSymbolsPath();

            //cleanup
            TestHelper.ConfigRestore(androidConfig);
            Directory.Delete(tempDirectory.FullName, true);
        }

        public void TestGradleSymbolsPath() {
            // We need to check if the expected folder(s) show up in the expected path.
            var expectedSubPath = "Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/symbols";
            var targetFolder = Path.Combine(
                Directory.GetParent(Application.dataPath).FullName, expectedSubPath);
            
            Assert.IsTrue(Directory.Exists(targetFolder));
            Assert.IsTrue(
                Directory.EnumerateDirectories(targetFolder, EmbracePostBuildProcessor.ARCH_DIR, SearchOption.TopDirectoryOnly).Any()
            );
        }

        /// <summary>
        /// Test Android build.
        /// </summary>
        // A full IL2CPP Android build. On CI with a cold Library cache this can take over 10 minutes.
        [Test, Order(1), Timeout(1_200_000)]
#if UNITY_EDITOR_OSX
        // CPU lightmapping is not supported on macOS arm64, and recompiling
        // scripts seems to trigger this to happen, causing an error which causes
        // test failures on CI (which has no GPU).
        [ConditionalIgnore(EmbraceTesting.REQUIRE_GRAPHICS_DEVICE, EmbraceTesting.REQUIRE_GRAPHICS_DEVICE_IGNORE_DESCRIPTION)]
#endif
        public void BuildAndroidTest()
        {
            var defaultConfig = AssetDatabaseUtil.LoadConfiguration<AndroidConfiguration>(ensureNotNull: false);

            Assert.NotNull(defaultConfig);

            // NOTE: The test config contains override values for all fields which are used to output a json file with all available config settings.
            var testConfig = Resources.Load<AndroidConfiguration>("TestConfigurations/TestAndroidConfiguration");

            // NOTE: With the swazzler update (7.3.0) the app_id and api_token must actually be valid now
            // If this test fails, make sure you are running unity with the start_unity.sh script in order to setup the env variables
            testConfig.AppId = Environment.GetEnvironmentVariable("EMBRACE_TEST_APP_ID");
            testConfig.SymbolUploadApiToken = Environment.GetEnvironmentVariable("EMBRACE_TEST_API_TOKEN");
          
            TestHelper.ConfigBackup(defaultConfig);
            TestHelper.CopyConfig(testConfig, defaultConfig);
            
            Assert.IsNotNull(testConfig.AppId);
            Assert.IsNotNull(testConfig.SymbolUploadApiToken);

            var userSymbolLevel = UnityEditor.Android.UserBuildSettings.DebugSymbols.level;
            var userSymbolFormat = UnityEditor.Android.UserBuildSettings.DebugSymbols.format;
            UnityEditor.Android.UserBuildSettings.DebugSymbols.level = Unity.Android.Types.DebugSymbolLevel.SymbolTable;
            UnityEditor.Android.UserBuildSettings.DebugSymbols.format = Unity.Android.Types.DebugSymbolFormat.Zip;
            
            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
            buildPlayerOptions.scenes = new[] { "Assets/Scenes/SampleScene.unity" };
            buildPlayerOptions.locationPathName = AssetDatabaseUtil.ProjectDirectory + "/Builds/Test Builds/AndroidBuild";
            buildPlayerOptions.target = BuildTarget.Android;
            buildPlayerOptions.options = BuildOptions.None;
            BuildResult summary = BuildAndroid(buildPlayerOptions);

            Assert.IsTrue(summary == BuildResult.Succeeded);

            // In older versions of Unity the reference to the default config will not survive the build, so we'll
            // reload it here before restoring its values.
            defaultConfig = AssetDatabaseUtil.LoadConfiguration<AndroidConfiguration>(ensureNotNull: false);

            //cleanup
            //

            TestHelper.ConfigRestore(defaultConfig);
            UnityEditor.Android.UserBuildSettings.DebugSymbols.level = userSymbolLevel;
            UnityEditor.Android.UserBuildSettings.DebugSymbols.format = userSymbolFormat;
        }

        private BuildResult BuildAndroid(BuildPlayerOptions buildPlayerOptions)
        {
            BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log("Build succeeded: " + summary.totalSize + " bytes");
            }

            if (summary.result == BuildResult.Failed)
            {
                Debug.Log("Build failed");
            }

            return summary.result;
        }
#endif

#if UNITY_IOS || UNITY_TVOS
        private bool _hasBuiltIOS;

        /// <summary>
        /// Test iOS build.
        /// </summary>
        [Test, Order(1)]
#if UNITY_EDITOR_OSX
        // CPU lightmapping is not supported on macOS arm64, and recompiling
        // scripts seems to trigger this to happen, causing an error which causes
        // test failures on CI (which has no GPU).
        [ConditionalIgnore(EmbraceTesting.REQUIRE_GRAPHICS_DEVICE, EmbraceTesting.REQUIRE_GRAPHICS_DEVICE_IGNORE_DESCRIPTION)]
#endif
        public void BuildiOSTest()
        {
            var defaultConfig = AssetDatabaseUtil.LoadConfiguration<IOSConfiguration>(ensureNotNull: false);

            Assert.NotNull(defaultConfig);

            // NOTE: The test config contains override values for all fields which is used to output a plist with all available config settings.
            var testConfig = Resources.Load<IOSConfiguration>("TestConfigurations/TestIOSConfiguration");

            TestHelper.ConfigBackup(defaultConfig);
            TestHelper.CopyConfig(testConfig, defaultConfig);

            BuildResult summary = BuildiOS();
            if (summary == BuildResult.Succeeded)
            {
                _hasBuiltIOS = true;
            }

            Assert.IsTrue(summary == BuildResult.Succeeded);

            // In older versions of Unity the reference to the default config will not survive the build, so we'll
            // reload it here before restoring its values.
            defaultConfig = AssetDatabaseUtil.LoadConfiguration<IOSConfiguration>(ensureNotNull: false);

            //cleanup
            TestHelper.ConfigRestore(defaultConfig);
        }

        /// <summary>
        /// Test that the iOS build no longer emits an Embrace-Info.plist (the Apple SDK does not read it), and that the
        /// App ID and API token are still written to the Xcode build settings for dSYM upload.
        /// </summary>
        [Test, Order(2)]
#if UNITY_EDITOR_OSX
        // CPU lightmapping is not supported on macOS arm64, and recompiling
        // scripts seems to trigger this to happen, causing an error which causes
        // test failures on CI (which has no GPU).
        [ConditionalIgnore(EmbraceTesting.REQUIRE_GRAPHICS_DEVICE, EmbraceTesting.REQUIRE_GRAPHICS_DEVICE_IGNORE_DESCRIPTION)]
#endif
        public void iOSBuild_DoesNotGeneratePlist_AndWritesSymbolUploadBuildSettings()
        {
            if (!_hasBuiltIOS)
            {
                BuildiOSTest();
            }

            string buildPath = AssetDatabaseUtil.ProjectDirectory + "/Builds/Test Builds/iOSBuild";
            Assert.IsFalse(File.Exists(buildPath + "/Embrace-Info.plist"));

            var testConfig = Resources.Load<IOSConfiguration>("TestConfigurations/TestIOSConfiguration");

            var project = new PBXProject();
            project.ReadFromFile(buildPath + "/Unity-iPhone.xcodeproj/project.pbxproj");
            var appTargetGuid = GetProjectNames(project)[0];

            Assert.AreEqual(testConfig.AppId, project.GetBuildPropertyForAnyConfig(appTargetGuid, EmbracePostBuildProcessor.PBXBuildSettingKey_EmbraceId));
            Assert.AreEqual(testConfig.SymbolUploadApiToken, project.GetBuildPropertyForAnyConfig(appTargetGuid, EmbracePostBuildProcessor.PBXBuildSettingKey_EmbraceToken));
        }

        /// <summary>
        /// Test if .pbxproj file is created.
        /// </summary>
        [Test, Order(2)]
#if UNITY_EDITOR_OSX
        // CPU lightmapping is not supported on macOS arm64, and recompiling
        // scripts seems to trigger this to happen, causing an error which causes
        // test failures on CI (which has no GPU).
        [ConditionalIgnore(EmbraceTesting.REQUIRE_GRAPHICS_DEVICE, EmbraceTesting.REQUIRE_GRAPHICS_DEVICE_IGNORE_DESCRIPTION)]
#endif
        public void PBXProjectTest()
        {
            if (!_hasBuiltIOS)
            {
                BuildiOSTest();
            }

            string filePath = AssetDatabaseUtil.ProjectDirectory + "/Builds/Test Builds/iOSBuild/Unity-iPhone.xcodeproj/project.pbxproj";
            Assert.IsTrue(File.Exists(filePath));
        }

#if !EMBRACE_DISABLE_IL2CPP_SYMBOL_MAPPING
        [Test, Order(2)]
#if UNITY_EDITOR_OSX
        // CPU lightmapping is not supported on macOS arm64, and recompiling
        // scripts seems to trigger this to happen, causing an error which causes
        // test failures on CI (which has no GPU).
        [ConditionalIgnore(EmbraceTesting.REQUIRE_GRAPHICS_DEVICE, EmbraceTesting.REQUIRE_GRAPHICS_DEVICE_IGNORE_DESCRIPTION)]
#endif
        public void EmbraceIl2CppUtility_ParseLineMappingsFromSourceInfo_ReturnsSameResult_AsUnityDefault()
        {
            if (!_hasBuiltIOS)
            {
                BuildiOSTest();
            }
            string buildPath = Path.Combine(AssetDatabaseUtil.ProjectDirectory, "Builds/Test Builds/iOSBuild");
            Assert.IsTrue(Directory.Exists(buildPath));
            string sourceDirectory = EmbraceIl2CppSymbolUtility.GetIl2CppSourceOutputPath(buildPath);
            Assert.IsTrue(Directory.Exists(sourceDirectory));
            string symbolDirectory = EmbraceIl2CppSymbolUtility.GetFinalIl2CppSymbolOutputPath(buildPath);
            Assert.IsTrue(Directory.Exists(symbolDirectory));
            string unityLineMappingsPath = Path.Combine(symbolDirectory, EmbraceIl2CppSymbolUtility.LINE_MAPPING_FILE_NAME);
            Assert.IsTrue(File.Exists(unityLineMappingsPath));

            const string TEST_LINE_MAPPINGS_FILE_NAME = "test_line_mappings.json";
            string generatedLineMappingsPath = Path.Combine(symbolDirectory, TEST_LINE_MAPPINGS_FILE_NAME);
            EmbraceIl2CppSymbolUtility.ParseLineMappingsFromSourceInfo(sourceDirectory, generatedLineMappingsPath);

            Dictionary<string, Dictionary<string, Dictionary<int, int>>> ourMappings =
                JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, Dictionary<int, int>>>>(File.ReadAllText(generatedLineMappingsPath));
            Dictionary<string, Dictionary<string, Dictionary<int, int>>> unityMappings =
                JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, Dictionary<int, int>>>>(File.ReadAllText(unityLineMappingsPath));

            Assert.AreEqual(ourMappings.Count, unityMappings.Count);

            foreach (var unityNativeSourceFile in unityMappings)
            {
                // The native source files Unity uses to generate the file are in a different directory than ours, so we
                // match on the file name rather than the full path
                string fuzzyMatchedKey = ourMappings.Keys.FirstOrDefault(f =>
                    Path.GetFileName(f) == Path.GetFileName(unityNativeSourceFile.Key));
                Assert.IsNotNull(fuzzyMatchedKey);
                var ourNativeSourceFile = ourMappings[fuzzyMatchedKey];
                foreach (var unityManagedSourceFile in unityNativeSourceFile.Value)
                {
                    var ourManagedSourceFile = ourNativeSourceFile[unityManagedSourceFile.Key];
                    foreach (var unityLineMapping in unityManagedSourceFile.Value)
                    {
                        Assert.AreEqual(unityLineMapping.Value, ourManagedSourceFile[unityLineMapping.Key]);
                    }
                }
            }
        }
#endif

        [Test, Order(500)] // The intention is for this test to go last
#if UNITY_EDITOR_OSX
        // CPU lightmapping is not supported on macOS arm64, and recompiling
        // scripts seems to trigger this to happen, causing an error which causes
        // test failures on CI (which has no GPU).
        [ConditionalIgnore(EmbraceTesting.REQUIRE_GRAPHICS_DEVICE, EmbraceTesting.REQUIRE_GRAPHICS_DEVICE_IGNORE_DESCRIPTION)]
#endif
        public void BuildiOSSimulatorTest()
        {
            var defaultConfig = AssetDatabaseUtil.LoadConfiguration<IOSConfiguration>(ensureNotNull: false);

            Assert.NotNull(defaultConfig);

            // NOTE: The test config contains override values for all fields which is used to output a plist with all available config settings.
            var testConfig = Resources.Load<IOSConfiguration>("TestConfigurations/TestIOSConfiguration");

            TestHelper.ConfigBackup(defaultConfig);
            TestHelper.CopyConfig(testConfig, defaultConfig);

            Assert.DoesNotThrow(() => BuildiOS(true));

            // This is an issue with 2019 where the defaultConfig does not survive the build process
            // As a result, we're reinitializing it before restoring.
            if (defaultConfig == null)
            {
                defaultConfig = AssetDatabaseUtil.LoadConfiguration<IOSConfiguration>(ensureNotNull: false);
            }

            //cleanup
            TestHelper.ConfigRestore(defaultConfig);
        }

        // The iOS project has two targets, a launcher and the framework, and we integrate with both.
        private static string[] GetProjectNames(PBXProject project)
        {
            return new[]
            {
                project.GetUnityMainTargetGuid(),
                project.GetUnityFrameworkTargetGuid()
            };
        }

        private BuildResult BuildiOS(bool buildSimulator = false)
        {
            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions();
            buildPlayerOptions.scenes = new[] { "Assets/Scenes/SampleScene.unity" };
            buildPlayerOptions.locationPathName = AssetDatabaseUtil.ProjectDirectory + "/Builds/Test Builds/iOSBuild";
            buildPlayerOptions.target = BuildTarget.iOS;
            buildPlayerOptions.options = BuildOptions.None;

            BuildReport report = default;
            BuildSummary summary = default;

            if (buildSimulator)
            {
                var userSdkVersion = PlayerSettings.iOS.sdkVersion;
                PlayerSettings.iOS.sdkVersion = iOSSdkVersion.SimulatorSDK;

                report = BuildPipeline.BuildPlayer(buildPlayerOptions);
                summary = report.summary;

                PlayerSettings.iOS.sdkVersion = userSdkVersion;
            }
            else
            {
                report = BuildPipeline.BuildPlayer(buildPlayerOptions);
                summary = report.summary;
            }

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log("Build succeeded: " + summary.totalSize + " bytes");
            }

            if (summary.result == BuildResult.Failed)
            {
                Debug.Log("Build failed");
            }

            return summary.result;
        }
#endif
    }
}
