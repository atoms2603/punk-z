using System;

namespace Core.Inventory
{
    [Serializable]
    public class InventorySlot
    {
        public InventoryItem Item;
        public int Quantity;

        public bool IsEmpty => Item == null || Quantity <= 0;

        public InventorySlot()
        {
            Clear();
        }

        public void Set(InventoryItem item, int quantity)
        {
            Item = item;
            Quantity = quantity;
        }

        public void Add(int amount)
        {
            Quantity += amount;
        }

        public void Remove(int amount)
        {
            Quantity -= amount;
            if (Quantity <= 0)
            {
                Clear();
            }
        }

        public void Clear()
        {
            Item = null;
            Quantity = 0;
        }
    }
}