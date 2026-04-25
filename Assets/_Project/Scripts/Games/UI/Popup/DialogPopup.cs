using Core.UIModule;
using System;

public partial class UIIds
{
    public const string DialogPopup = "dialog_popup";
}

namespace Games.UI.Popup
{
    [Serializable]
    public class DialogPopupArgs : UIParam
    {
    }

    public class DialogPopup : BasePopup<DialogPopupArgs>
    {
        private void Awake()
        {
        }

        public override void OnSetup(UIParam args)
        {
            base.OnSetup(args);
            if (args == null) return;
        }
    }
}