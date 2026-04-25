using System;
using UnityEngine;

namespace Core.UIModule
{
    [RequireComponent(typeof(RectTransform))]
    public class FillParentFitter : MonoBehaviour
    {
        private void Refresh()
        {
            var rectTransform = GetComponent<RectTransform>();
            var parentRectTransform = rectTransform.parent as RectTransform;
            if (parentRectTransform != null)
            {
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.offsetMin = Vector2.zero;
                rectTransform.offsetMax = Vector2.zero;
            }
            rectTransform.sizeDelta = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;
            rectTransform.localScale = Vector3.one;
        }

        private void OnPreRender()
        {
            Refresh();
        }

        private void OnEnable()
        {
            Refresh();
        }

        private void OnValidate()
        {
            Refresh();
        }
    }
}