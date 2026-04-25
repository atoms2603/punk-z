using UnityEngine;

namespace Core.UIModule
{
    /// <summary>
    /// Non-generic base for Screens (primary UI states).
    /// </summary>
    public class BaseScreen : BaseUI
    {
        public override void Close()
        {
            Debug.LogError("Screen dont support Close operation. Use UIManager to change screens.");
        }
    }

    /// <summary>
    /// Generic base for Screens with typed setup args.
    /// </summary>
    public abstract class BaseScreen<TArgs> : BaseScreen where TArgs : UIParam
    {
        /// <summary>
        /// Fallback binder for ID-driven flows.
        /// </summary>
        public override void OnSetup(UIParam payload)
        {
        }
    }
}
