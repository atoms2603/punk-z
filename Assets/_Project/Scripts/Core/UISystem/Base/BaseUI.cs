using UnityEngine;

namespace Core.UIModule
{
    /// <summary>
    /// Common base for all UI components. UIManager invokes these hooks.
    /// </summary>
    public abstract class BaseUI : MonoBehaviour
    {
        public string Id;
        public virtual void OnShow() { gameObject.SetActive(true); }
        public virtual void OnHide() { gameObject.SetActive(false); }
        public virtual void OnFocusGained() { }
        public virtual void OnFocusLost() { }

        /// <summary>
        /// Fallback payload setup used by ID-driven flows when no typed args are available.
        /// </summary>
        public virtual void OnSetup(UIParam payload) { }

        public abstract void Close();
    }
}
