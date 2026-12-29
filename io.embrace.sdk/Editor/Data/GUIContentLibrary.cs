using System;
using System.Collections.Generic;
using UnityEngine;

namespace EmbraceSDK.EditorView
{
    public class GUIContentLibrary
    {
        public enum GUIContentIdentifier
        {
            GettingStartedLabelAppId,
            GettingStartedLabelAPIToken,
            GettingStartedErrorBaseProjectTemplateMissing,
            GettingStartedErrorLauncherTemplateMissing,
            GettingStartedErrorGradlePropertiesTemplateMissing,
            GettingStartedErrorBaseProjectTemplateMissingImport,
            GettingStartedErrorLauncherTemplateMissingPluginImport,
            GettingStartedErrorGradlePropertiesTemplateMissingAndroidX,
            GettingStartedErrorGradlePropertiesTemplateMissingJetifier,
            GettingStartedErrorSettingsTemplateMissing,
            GettingStartedErrorSettingsTemplateMissingMavenCentral,
        }

        Dictionary<GUIContentIdentifier, (GUIContent content, GUIStyle style)> guiContentMap = new Dictionary<GUIContentIdentifier, (GUIContent, GUIStyle)>();

        public (GUIContent content, GUIStyle style) GetContentTuple(GUIContentIdentifier identifier)
        {
            if (guiContentMap.TryGetValue(identifier, out var tuple))
            {
                return tuple;
            }
            // Lazy Load and return
            LazyCreate(identifier);
            if (guiContentMap.TryGetValue(identifier, out tuple))
            {
                return tuple;
            }
            throw new ArgumentException($"No mapping defined in GUIContentLibrary for {identifier}");
        }

        private void LazyCreate(GUIContentIdentifier identifier)
        {
            switch (identifier)
            {
                case GUIContentIdentifier.GettingStartedLabelAppId:
                    guiContentMap[GUIContentIdentifier.GettingStartedLabelAppId] = 
                        (new GUIContent("App ID", EmbraceTooltips.AppId),
                            new GUIStyle(StaticStyleConfigs.DefaultTextStyle.guiStyle) { fixedWidth = 160 });
                    break;
                case GUIContentIdentifier.GettingStartedLabelAPIToken:
                    guiContentMap[GUIContentIdentifier.GettingStartedLabelAPIToken] = 
                        (new GUIContent("Symbol Upload API Token", EmbraceTooltips.ApiToken),
                            new GUIStyle(StaticStyleConfigs.DefaultTextStyle.guiStyle) { fixedWidth = 160 });
                    break;
                case GUIContentIdentifier.GettingStartedErrorBaseProjectTemplateMissing:
                    guiContentMap[GUIContentIdentifier.GettingStartedErrorBaseProjectTemplateMissing] =
                        (new GUIContent("Base Project Template Override Missing"),
                            new GUIStyle(StaticStyleConfigs.WarningBoxStyle.guiStyle)
                            {
                                alignment = TextAnchor.MiddleCenter, normal =
                                    new GUIStyleState()
                                    {
                                        textColor = new Color(220f/ 255f, 93f/255f, 105f/255f, 1),
                                        background = StaticStyleConfigs.DefaultTextStyle.guiStyle.normal.background,
                                    }
                            });
                    break;
                case GUIContentIdentifier.GettingStartedErrorLauncherTemplateMissing:
                    guiContentMap[GUIContentIdentifier.GettingStartedErrorLauncherTemplateMissing] = 
                        (new GUIContent("Launcher Template Override Missing"),
                            new GUIStyle(StaticStyleConfigs.WarningBoxStyle.guiStyle)
                            {
                                alignment = TextAnchor.MiddleCenter, normal =
                                    new GUIStyleState()
                                    {
                                        textColor = new Color(220f/ 255f, 93f/255f, 105f/255f, 1),
                                        background = StaticStyleConfigs.DefaultTextStyle.guiStyle.normal.background,
                                    }
                            });
                    break;
                case GUIContentIdentifier.GettingStartedErrorGradlePropertiesTemplateMissing:
                    guiContentMap[GUIContentIdentifier.GettingStartedErrorGradlePropertiesTemplateMissing] =
                        (new GUIContent("Gradle Properties Override Missing"), 
                            new GUIStyle(StaticStyleConfigs.WarningBoxStyle.guiStyle)
                            {
                                alignment = TextAnchor.MiddleCenter, normal =
                                    new GUIStyleState()
                                    {
                                        textColor = new Color(220f/ 255f, 93f/255f, 105f/255f, 1),
                                        background = StaticStyleConfigs.DefaultTextStyle.guiStyle.normal.background,
                                    }
                            });
                    break;
                case GUIContentIdentifier.GettingStartedErrorBaseProjectTemplateMissingImport:
                    guiContentMap[GUIContentIdentifier.GettingStartedErrorBaseProjectTemplateMissingImport] = 
                        (new GUIContent("Missing Import Statement in Base Project Template"), 
                            new GUIStyle(StaticStyleConfigs.WarningBoxStyle.guiStyle)
                            {
                                alignment = TextAnchor.MiddleCenter, normal =
                                    new GUIStyleState()
                                    {
                                        textColor = new Color(220f/ 255f, 93f/255f, 105f/255f, 1),
                                        background = StaticStyleConfigs.DefaultTextStyle.guiStyle.normal.background,
                                    }
                            });
                    break;
                case GUIContentIdentifier.GettingStartedErrorLauncherTemplateMissingPluginImport:
                    guiContentMap[GUIContentIdentifier.GettingStartedErrorLauncherTemplateMissingPluginImport] = 
                        (new GUIContent("Didn't find Embrace Plugin import in Launcher Template"), 
                            new GUIStyle(StaticStyleConfigs.WarningBoxStyle.guiStyle)
                            {
                                alignment = TextAnchor.MiddleCenter, normal =
                                    new GUIStyleState()
                                    {
                                        textColor = new Color(220f/ 255f, 93f/255f, 105f/255f, 1),
                                        background = StaticStyleConfigs.DefaultTextStyle.guiStyle.normal.background,
                                    }
                            });
                    break;
                case GUIContentIdentifier.GettingStartedErrorGradlePropertiesTemplateMissingAndroidX:
                    guiContentMap[GUIContentIdentifier.GettingStartedErrorGradlePropertiesTemplateMissingAndroidX] = 
                        (new GUIContent("Didn't find android.useAndroidX=true in gradleTemplate.properties"), 
                            new GUIStyle(StaticStyleConfigs.WarningBoxStyle.guiStyle)
                            {
                                alignment = TextAnchor.MiddleCenter, normal =
                                    new GUIStyleState()
                                    {
                                        textColor = new Color(220f/ 255f, 93f/255f, 105f/255f, 1),
                                        background = StaticStyleConfigs.DefaultTextStyle.guiStyle.normal.background,
                                    }
                            });
                    break;
                case GUIContentIdentifier.GettingStartedErrorGradlePropertiesTemplateMissingJetifier:
                    guiContentMap[GUIContentIdentifier.GettingStartedErrorGradlePropertiesTemplateMissingJetifier] = 
                        (new GUIContent("Didn't find android.enableJetifier=true in gradleTemplate.properties"), 
                            new GUIStyle(StaticStyleConfigs.WarningBoxStyle.guiStyle)
                            {
                                alignment = TextAnchor.MiddleCenter, normal =
                                    new GUIStyleState()
                                    {
                                        textColor = new Color(220f/ 255f, 93f/255f, 105f/255f, 1),
                                        background = StaticStyleConfigs.DefaultTextStyle.guiStyle.normal.background,
                                    }
                            });
                    break;
                case GUIContentIdentifier.GettingStartedErrorSettingsTemplateMissing:
                    guiContentMap[GUIContentIdentifier.GettingStartedErrorSettingsTemplateMissing] = 
                        (new GUIContent("Settings Template Override Missing"), 
                            new GUIStyle(StaticStyleConfigs.WarningBoxStyle.guiStyle)
                            {
                                alignment = TextAnchor.MiddleCenter, normal =
                                    new GUIStyleState()
                                    {
                                        textColor = new Color(220f/ 255f, 93f/255f, 105f/255f, 1),
                                        background = StaticStyleConfigs.DefaultTextStyle.guiStyle.normal.background,
                                    }
                            });
                    break;
                case GUIContentIdentifier.GettingStartedErrorSettingsTemplateMissingMavenCentral:
                    guiContentMap[GUIContentIdentifier.GettingStartedErrorSettingsTemplateMissingMavenCentral] =
                        (new GUIContent("Missing Maven Central Repository Declaration in Settings Template"),
                            new GUIStyle(StaticStyleConfigs.WarningBoxStyle.guiStyle)
                            {
                                alignment = TextAnchor.MiddleCenter, normal =
                                    new GUIStyleState()
                                    {
                                        textColor = new Color(220f/ 255f, 93f/255f, 105f/255f, 1),
                                        background = StaticStyleConfigs.DefaultTextStyle.guiStyle.normal.background,
                                    }
                            });
                    break;
            }
        }
    }
}