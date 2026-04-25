using Core.Inventory;
using Core.UIModule;
using DG.Tweening;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [Header("Item Data")]
    [SerializeField] private string _itemId;
    [SerializeField] private int _quantity = 1;
    [SerializeField] private bool _stackable = true;
    [SerializeField] private int _maxStack = 99;

    [Header("Visual")]
    [SerializeField] private SpriteRenderer _iconRenderer;

    [Header("Pickup Effect")]
    [Tooltip("Usually inventory icon / bag UI transform")]
    [SerializeField] private Transform _flyTarget;
    [SerializeField] private Canvas _targetCanvas;
    [SerializeField] private float _flyDuration = 0.4f;

    private void Awake()
    {
        _iconRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void Pickup()
    {
        var inventoryItem = new InventoryItem(_itemId, _itemId, "", _iconRenderer.sprite, _stackable, _maxStack);
        bool added = InventoryManager.Instance.AddItem(inventoryItem, _quantity);

        if (!added)
            return;

        PlayPickupEffect();
    }

    private void PlayPickupEffect()
    {
        if (_flyTarget == null || _targetCanvas == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 worldTargetPos = GetWorldPositionFromUI(_flyTarget, _targetCanvas);

        Sequence seq = DOTween.Sequence();

        seq.Join(transform.DOMove(worldTargetPos, _flyDuration)
            .SetEase(Ease.InQuad));

        seq.Join(transform.DOScale(0.2f, _flyDuration)
            .SetEase(Ease.InBack));

        seq.OnComplete(() =>
        {
            Destroy(gameObject);
        });
    }

    private Vector3 GetWorldPositionFromUI(Transform uiTarget, Canvas canvas)
    {
        RectTransform rect = uiTarget as RectTransform;
        Camera worldCamera = Camera.main;
        Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(cam, rect.position);

        screenPos.z = Mathf.Abs(worldCamera.transform.position.z - transform.position.z);

        return worldCamera.ScreenToWorldPoint(screenPos);
    }
}