using Core.Inventory;
using Core.UIModule;
using System;
using UnityEngine;

public partial class UIIds
{
    public const string InventoryPopup = "inventory_popup";
}

namespace Games.UI.Popup
{
    [Serializable]
    public class InventoryPopupArgs : UIParam
    {
    }

    public class InventoryPopup : BasePopup<InventoryPopupArgs>
    {
        [SerializeField] private Transform _content;
        [SerializeField] private InventorySlotUI _slotPrefab;

        private void Awake()
        {
            InventoryManager.Instance.OnInventoryChanged += Refresh;
        }

        private void OnDestroy()
        {
            if (InventoryManager.Instance != null)
                InventoryManager.Instance.OnInventoryChanged -= Refresh;
        }

        public override void OnSetup(UIParam args)
        {
            base.OnSetup(args);
            if (args == null) return;
            Refresh();
        }

        private void Refresh()
        {
            ClearSlots();

            var slots = InventoryManager.Instance.Slots;

            foreach (var slot in slots)
            {
                var ui = Instantiate(_slotPrefab, _content);

                if (slot.IsEmpty)
                {
                    ui.Clear();
                }
                else
                {
                    ui.Bind(slot.Item.ItemId, slot.Item.Icon, slot.Quantity);
                }
            }
        }

        private void ClearSlots()
        {
            for (int i = _content.childCount - 1; i >= 0; i--)
            {
                Destroy(_content.GetChild(i).gameObject);
            }
        }
    }
}