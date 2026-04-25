using UnityEngine;

namespace Core.UIModule
{
    /// <summary>
    /// Lightweight handle to a spawned UI instance.
    /// </summary>
    public class UIHandle
    {
        public string Id { get; }
        public UILayer Layer { get; }
        public GameObject Instance { get; private set; }
        public bool IsOpen => Instance != null && Instance.activeInHierarchy;

        public UIHandle(string id, UILayer layer, GameObject instance)
        {
            Id = id;
            Layer = layer;
            Instance = instance;
        }

        /// <summary>
        /// Close and destroy the UI instance.
        /// </summary>
        public void Close()
        {
            if (Instance == null) return;
            Object.Destroy(Instance);
            Instance = null;
        }
    }
}

