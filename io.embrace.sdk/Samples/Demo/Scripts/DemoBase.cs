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
            Embrace.Instance.StartSDK();

            var sceneSelector = FindAnyObjectByType<SceneSelector>();
            if (sceneSelector != null)
            {
                GameObject go = new GameObject("sceneSelector");
                go.AddComponent(typeof(SceneSelector));
            }
        }
    }
}
