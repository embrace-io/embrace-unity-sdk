using EmbraceSDK.EditorView;
using EmbraceSDK;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using EmbraceSDK.Internal;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Embrace.Tools
{
    /// <summary>
    /// Simple Tool used for debugging SDK during development.
    /// </summary>
    internal class DebuggerTool : ToolEditorWindow
    {
        private const string DEVELOPER_MODE_DEFINE = "DeveloperMode";
        private static readonly NamedBuildTarget[] MobileBuildTargets = { NamedBuildTarget.Android, NamedBuildTarget.iOS };

        public bool developerMode;

        private int tabs;
        public enum JsonFileTypes
        {
            None,
            EmbraceSdkInfo,
            PublisherData
        }
        private int indexJsonFileType;

        [MenuItem("Embrace/Debugger Tool")]
        public static void Init()
        {
            EmbraceEditorWindow.Setup();
            // Get existing open window or if none, make a new one:
            DebuggerTool window = (DebuggerTool)GetWindow(typeof(DebuggerTool));
            window.Show();
        }

        public override void Awake()
        {
#if DeveloperMode
            developerMode = true;
#endif
        }

        public override void OnGUI()
        {
            base.OnGUI();

            GUILayout.BeginVertical(StaticStyleConfigs.DarkBoxStyle.guiStyle);
            GUILayout.Label("Debugger Tool", StaticStyleConfigs.LabelHeaderStyle.guiStyle);
            GUILayout.Label("version 1.2.0", StaticStyleConfigs.HeaderTextStyle.guiStyle);
            GUILayout.EndVertical();

            tabs = GUILayout.Toolbar(tabs, new string[] { "Sandbox", "Commonly Used" });

            GUILayout.BeginVertical(StaticStyleConfigs.LightBoxStyle.guiStyle);
            switch (tabs)
            {
                case 0:
                    SandBox();
                    break;
                case 1:
                    Common();
                    break;
                default:
                    break;
            }
            GUILayout.EndVertical();
        }

        private void SandBox()
        {
            GUILayout.Space(StaticStyleConfigs.Space);
            GUILayout.Label("Create json file", StaticStyleConfigs.DefaultTextStyle.guiStyle);
            indexJsonFileType = EditorGUILayout.Popup(indexJsonFileType, new string[] { "None", "EmbraceSdkInfo", "PublisherData" });
            if (GUILayout.Button("Create"))
            {
                CreateJsonFile(indexJsonFileType);
            }

            GUILayout.Space(StaticStyleConfigs.Space);
            GUILayout.Label("Show filepath:", StaticStyleConfigs.DefaultTextStyle.guiStyle);
            if (GUILayout.Button("path"))
            {
                Debug.Log(EditorApplication.applicationContentsPath);
            }
        }

        private void Common()
        {
            GUILayout.Label("Toggle Editor Mode", StaticStyleConfigs.DefaultTextStyle.guiStyle);
            if (developerMode)
            {
                if (GUILayout.Button("Disable Editor Mode"))
                {
                    UpdateMobileDefineSymbols(defines => RemoveCompilerDefines(defines, DEVELOPER_MODE_DEFINE));

                    developerMode = false;
                }
            }
            else
            {
                if (GUILayout.Button("Editor Mode"))
                {
                    UpdateMobileDefineSymbols(defines => AddCompilerDefines(defines, DEVELOPER_MODE_DEFINE));

                    developerMode = true;
                }
            }

            GUILayout.Space(StaticStyleConfigs.Space);
            GUILayout.Label("Open Welcome Editor", StaticStyleConfigs.DefaultTextStyle.guiStyle);
            if (GUILayout.Button("Welcome Editor Window"))
            {
                WelcomeEditorWindow.Init();
            }

            GUILayout.Space(StaticStyleConfigs.Space);
            GUILayout.Label("Start Installation process", StaticStyleConfigs.DefaultTextStyle.guiStyle);
            if (GUILayout.Button("Install"))
            {
                Installation.InitializeOnLoad();
            }
        }

        /// <summary>
        /// Applies <paramref name="update"/> to the scripting define symbols of every mobile build target.
        /// </summary>
        private static void UpdateMobileDefineSymbols(Func<string, string> update)
        {
            foreach (NamedBuildTarget target in MobileBuildTargets)
            {
                string defines = PlayerSettings.GetScriptingDefineSymbols(target);
                PlayerSettings.SetScriptingDefineSymbols(target, update(defines));
            }
        }

        private static string RemoveCompilerDefines(string defines, params string[] toRemove)
        {
            List<string> splitDefines = new List<string>(defines.Split(new char[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries));
            foreach (var remove in toRemove)
                splitDefines.Remove(remove);

            return string.Join(";", splitDefines.ToArray());
        }

        private static string AddCompilerDefines(string defines, params string[] toAdd)
        {
            List<string> splitDefines = new List<string>(defines.Split(new char[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries));
            foreach (var add in toAdd)
                if (!splitDefines.Contains(add))
                    splitDefines.Add(add);

            return string.Join(";", splitDefines.ToArray());
        }

        private void CreateJsonFile(int indexJsonFileType)
        {
            object obj = null;
            JsonFileTypes type = JsonFileTypes.None;
            switch (indexJsonFileType)
            {
                case (int)JsonFileTypes.EmbraceSdkInfo:
                    type = JsonFileTypes.EmbraceSdkInfo;
                    obj = new EmbraceSdkInfo();
                    break;
                case (int)JsonFileTypes.PublisherData:
                    type = JsonFileTypes.PublisherData;
                    obj = new PublisherData();
                    break;
                default:
                    break;
            }

            if (type == JsonFileTypes.None) return;
            System.IO.File.WriteAllText(string.Format(Application.dataPath + "/Tools/Resources/{0}.json", type.ToString()), JsonUtility.ToJson(obj));
        }
    }
}