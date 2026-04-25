using Core.Pool;
using Core.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Inventory
{
    public class InventoryManager : MonoSingleton<InventoryManager>
    {
        [SerializeField] private int capacity = 30;

        private List<InventorySlot> _slots;

        public IReadOnlyList<InventorySlot> Slots => _slots;

        // Events (UI / gameplay subscribe)
        public event Action OnInventoryChanged;

        protected override void Awake()
        {
            base.Awake();
            Initialize();
        }

        private void Initialize()
        {
            _slots = new List<InventorySlot>(capacity);
            for (int i = 0; i < capacity; i++)
            {
                _slots.Add(new InventorySlot());
            }
        }

        #region Public API

        public bool AddItem(InventoryItem item, int amount = 1)
        {
            if (item == null || amount <= 0)
                return false;

            if (item.IsStackable)
            {
                if (TryAddToExistingStack(item, amount))
                {
                    NotifyChanged();
                    return true;
                }
            }

            if (TryAddToEmptySlot(item, amount))
            {
                NotifyChanged();
                return true;
            }

            return false;
        }

        public bool RemoveItem(string itemId, int amount = 1)
        {
            if (amount <= 0)
                return false;

            foreach (var slot in _slots)
            {
                if (slot.IsEmpty)
                    continue;

                if (slot.Item.ItemId == itemId)
                {
                    slot.Remove(amount);
                    NotifyChanged();
                    return true;
                }
            }

            return false;
        }

        public bool HasItem(string itemId, int amount = 1)
        {
            int count = 0;

            foreach (var slot in _slots)
            {
                if (!slot.IsEmpty && slot.Item.ItemId == itemId)
                {
                    count += slot.Quantity;
                    if (count >= amount)
                        return true;
                }
            }

            return false;
        }

        public void ClearInventory()
        {
            foreach (var slot in _slots)
            {
                slot.Clear();
            }

            NotifyChanged();
        }

        #endregion

        #region Internal Logic

        private bool TryAddToExistingStack(InventoryItem item, int amount)
        {
            foreach (var slot in _slots)
            {
                if (slot.IsEmpty)
                    continue;

                if (slot.Item.ItemId == item.ItemId &&
                    slot.Quantity < item.MaxStack)
                {
                    int spaceLeft = item.MaxStack - slot.Quantity;
                    int addAmount = Mathf.Min(spaceLeft, amount);

                    slot.Add(addAmount);
                    amount -= addAmount;

                    if (amount <= 0)
                        return true;
                }
            }

            return false;
        }

        private bool TryAddToEmptySlot(InventoryItem item, int amount)
        {
            foreach (var slot in _slots)
            {
                if (!slot.IsEmpty)
                    continue;

                int addAmount = item.IsStackable
                    ? Mathf.Min(amount, item.MaxStack)
                    : 1;

                slot.Set(item, addAmount);
                amount -= addAmount;

                if (amount <= 0)
                    return true;
            }

            return false;
        }

        private void NotifyChanged()
        {
            OnInventoryChanged?.Invoke();
        }

        #endregion
    }
}