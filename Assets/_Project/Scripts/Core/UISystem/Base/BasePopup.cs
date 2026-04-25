using System;

namespace Core.UIModule
{
    /// <summary>
    /// Non-generic base for Popups (modal UI on top).
    /// </summary>
    public class BasePopup : BaseUI
    {
        public override void Close()
        {
            UIManager.Instance.ClosePopup(this);
        }
    }

    /// <summary>
    /// Generic base for Popups with typed args and typed result.
    /// UIManager can subscribe to Completed to resolve callbacks/Tasks.
    /// </summary>
    public abstract class BasePopup<TArgs> : BasePopup where TArgs : UIParam
    {
        private bool _completed;

        public override void OnSetup(UIParam payload)
        {
        }
    }
    
    /// <summary>
    /// Generic base for Popups with typed args and typed result.
    /// UIManager can subscribe to Completed to resolve callbacks/Tasks.
    /// </summary>
    public abstract class BasePopup<TArgs, TResult> : BasePopup where TArgs : UIParam
    {
        private bool _completed;
        public event Action<TResult> Completed;

        /// <summary>
        /// Complete this popup with a result. Safe to call once; subsequent calls are ignored.
        /// </summary>
        protected void Complete(TResult result)
        {
            if (_completed)
            {
                Close();
                return;
            }
            _completed = true;
            var action = Completed; // cache to avoid missing refs
            Close();
            action?.Invoke(result);
        }

        public void OnDespawn()
        {
            Completed = null;
            _completed = false;
        }

        public void OnSpawn()
        {
            Completed = null;
            _completed = false;
        }
    }
}
