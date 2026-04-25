using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Games.UI.Popup
{
    public class InventorySlotUI : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _quantityText;

        public void Bind(string itemId, Sprite icon, int quantity)
        {
            _icon.sprite = icon;
            _quantityText.text = quantity.ToString();
        }

        public void Clear()
        {
            _icon.enabled = false;
            _quantityText.text = string.Empty;
        }
    }
}
