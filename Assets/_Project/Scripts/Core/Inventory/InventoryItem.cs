using System;
using UnityEngine;

namespace Core.Inventory
{
    [Serializable]
    public class InventoryItem
    {
        public string ItemId;
        public string Name;
        public string Description;
        public Sprite Icon;
        public bool IsStackable;
        public int MaxStack;

        public InventoryItem(string itemId, string name, string description, Sprite icon, bool isStackable = true, int maxStack = 99)
        {
            ItemId = itemId;
            Name = name;
            Description = description;
            Icon = icon;
            IsStackable = isStackable;
            MaxStack = maxStack;
        }

    }
}