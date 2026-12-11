using System;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Serialization;

namespace EmbraceSDK.EditorView
{
    /// <summary>
    /// iOS specific configuration data set by the editor windows. The App ID and API token are written to the Xcode
    /// project's build settings for dSYM upload. All other iOS SDK options are configured at runtime via EmbraceStartupArgs.
    /// </summary>
#if DeveloperMode
    [CreateAssetMenu(fileName = "IOSConfiguration", menuName = "EmbraceSDK/IOSConfiguration")]
#endif
    [Serializable]
    public class IOSConfiguration : EmbraceConfiguration, ITooltipPropertiesProvider
    {
        [Tooltip(EmbraceTooltips.AppId)]
        [SerializeField]
        [FormerlySerializedAs("API_KEY")]
        [JsonProperty("API_KEY")]
        private string appId = string.Empty;

        public override string AppId
        {
            get => appId;
            set => appId = value;
        }

        [Tooltip(EmbraceTooltips.ApiToken)]
        [SerializeField]
        [FormerlySerializedAs("API_TOKEN")]
        [JsonProperty("API_TOKEN")]
        private string symbolUploadApiToken = string.Empty;

        public override string SymbolUploadApiToken
        {
            get => symbolUploadApiToken;
            set => symbolUploadApiToken = value;
        }

        public override EmbraceDeviceType DeviceType => EmbraceDeviceType.IOS;

        public override void SetDefaults()
        {
            appId = string.Empty;
            symbolUploadApiToken = string.Empty;
        }
    }
}
