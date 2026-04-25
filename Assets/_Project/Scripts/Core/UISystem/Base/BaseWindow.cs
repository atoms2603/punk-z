namespace Core.UIModule
{
    /// <summary>
    /// Non-generic base for Windows (panels on top of Screens).
    /// </summary>
    public class BaseWindow : BaseUI
    {
        public override void Close()
        {
            UIManager.Instance.CloseWindow(this);
        }
    }

    /// <summary>
    /// Generic base for Windows with typed setup args.
    /// </summary>
    public abstract class BaseWindow<TArgs> : BaseWindow where TArgs : UIParam
    {
        public override void OnSetup(UIParam payload)
        {

        }
    }
}
