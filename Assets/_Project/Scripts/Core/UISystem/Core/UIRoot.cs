using UnityEngine;

namespace Core.UIModule
{
    /// <summary>
    /// Holds references to the four UI layers under the UIRoot.
    /// This component should live on the UIRoot GameObject (DontDestroyOnLoad).
    /// </summary>
    public class UIRoot : MonoBehaviour
    {
        [Header("Layer Roots")] 
        public Transform HUDLayer;
        public Transform PopupLayer;
        public Transform TopLayer;
        public Transform TutorialLayer;

        /// <summary>
        /// Helper to check if all layers are assigned.
        /// </summary>
        public bool HasAllLayers => HUDLayer && PopupLayer && TopLayer && TutorialLayer;
    }
}

