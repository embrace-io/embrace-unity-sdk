using UnityEngine;

namespace EmbraceSDK.Demo
{
    /// <summary>
    /// Base class to help setup scenes and Embrace SDK.
    /// </summary>
    public class DemoBase : MonoBehaviour
    {
        protected void Awake()
        {
            // The SDK is started once, as early as possible, by SetupEmbraceDemo in the Demo Home scene.
            // Demo modules should not call StartSDK() themselves: on iOS it requires EmbraceStartupArgs,
            // and it should be awaited before making other SDK calls.
            if (!Embrace.Instance.IsStarted)
            {
                Debug.LogWarning("[Embrace Demo] The Embrace SDK has not been started. Launch the demo from the Demo Home scene.");
            }

            #if UNITY_2022_3_OR_NEWER
            var sceneSelector = FindAnyObjectByType<SceneSelector>();
            #else
            var sceneSelector = FindObjectOfType<SceneSelector>();
            #endif
            if (sceneSelector != null)
            {
                GameObject go = new GameObject("sceneSelector");
                go.AddComponent(typeof(SceneSelector));
            }
        }
    }
}
