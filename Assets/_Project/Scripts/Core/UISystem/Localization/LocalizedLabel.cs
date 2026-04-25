using TMPro;
using UnityEngine;

namespace Core.UIModule
{
    [RequireComponent(typeof(TMP_Text))]
    public class LocalizedLabel : MonoBehaviour
    {
        [SerializeField] private string _key;
        private TMP_Text _text;

        private void Awake()
        {
            _text = GetComponent<TMP_Text>();
            LocalizationService.OnLocaleChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            LocalizationService.OnLocaleChanged -= Refresh;
        }

        private void Refresh()
        {
            if (_text == null) return;
            _text.text = LocalizationService.Get(_key);
        }
    }
}

