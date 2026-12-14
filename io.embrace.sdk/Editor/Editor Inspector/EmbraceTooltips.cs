using UnityEngine;

namespace EmbraceSDK.EditorView
{
    public static class EmbraceTooltips
    {
        public const string AppId = "The 5-character App ID assigned to your app in the Embrace dashboard during creation.";
        public const string ApiToken = "This is the 32-digit hexadecimal token for your Embrace account that allows upload of symbolication files.";
        public const string MaxSessionSeconds = "Automate the end of the session every x amount of seconds (Min of 60 sec and Max of 604800)";
        public const string NdkEnabled = "Enable Native Development Kit (NDK) a set of tools that allows you to use C and C++ code with Android.";
        public const string ReportDiskUsage = "Selects whether the SDK collects disk usage for the app.";
        public const string CrashHandler = "Sets whether to enable the SDK from connecting to the uncaught exception handler.";
        public const string CaptureRequestContentLength = "Disable the gzip encoding for network calls.";
        public const string EnableNativeMonitoring = "Enable to capture network requests done through the Java URLConnection class.";
        public const string TrackIdHeader = "Sets the name of the header used for the trace ID. Defaults to \"x-emb-trace-id\".";
        public const string AsyncEnd = "Session messages will be uploaded asynchronously at the end of sessions. Enable this to reduce the chance that an upload will cause an ANR. Disable if you prefer to avoid some amount of sessions being uploaded in the following session.";
        public const string AutomaticallyEnd = "Sets whether the startup moment is automatically ended.";
        public const string CaptureQueryParams = "Sets whether to enable capturing of web view query parameters.";
        public const string WebViewEnableAndroid = "Sets whether to enable capturing of web views.";
        public const string StartupMomentScreenshotEnabled = "Selects whether the Embrace startup moment will take a screenshot on completion.";
        public const string CaptureCoordinates = "Selects whether to capture the tap coordinates within the app. When disabled, Embrace still captures taps, but without exact coordinates.";
        public const string DisabledUrlPatterns = "Use this field to specify an array of regex strings that prevent network requests with matching URLs from being captured";
        public const string BaseUrls = "Mock API Tool base URLs.";
        public const string ScriptingDefineSymbols = "These settings determine which Embrace SDK configuration symbols to define in list found at:\n\"Project Settings > Player > Other Settings > Script Compliation\"";
        public const string DataDir = "Sets the directory where the Embrace SDK configuration data will be stored. The path is relative to the Assets folder.";
        public const string DataDirButton = "Setting a new data directory will relocate your existing configuration data.";
        public const string AutomatedNetworkCaptureWeaving = "When enabled, Embrace will weave network capture code into script assemblies to automatically capture network calls through UnityWebRequest and HttpClient.";
        public const string WeaverEditorOnly = "When enabled, automated network capture weaving will be skipped while in editor to reduce compile time.";
        public const string CaptureDataProcessingErrors = "When enabled, data processing errors from UnityWebRequest DownloadHandlers will be logged automatically even if the request itself is successful.";
        public const string StartupSpanCapture = "When enabled, Embrace will capture a span from the time the app starts until the various startup tasks are completed. This is useful for understanding the startup performance of your app.";
        public const string StartupSpanEmbraceSDKStart = "When enabled, Embrace will capture a span from the time the application starts until the Embrace SDK is started.";
        public const string StartupSpanAppReady = "When enabled, Embrace will capture a span from the time the application starts until the developer calls EmbraceStartupSpans.CallAppReady().";
        public const string StartupSpanFirstSceneLoaded = "When enabled, Embrace will capture a span from the time the application starts until the first scene is loaded.";
        public const string StartupSpanTimeToInteract = "When enabled, Embrace will capture a span from the time the application starts until the developer calls EmbraceStartupSpans.CallTimeToInteract().";
        public const string SceneLoadSpans = "When enabled, Embrace will automatically capture spans for scene load times.";
    }
}