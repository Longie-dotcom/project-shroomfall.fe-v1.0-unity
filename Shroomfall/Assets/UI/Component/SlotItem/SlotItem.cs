using Assets.UI.HUD.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

[RequireComponent(typeof(CanvasGroup))]
public class SlotItem : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    #region Attributes
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text quantityText;

    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;

    private Transform originalParent;
    private bool wasDropped;
    #endregion

    #region Properties
    public int SlotIndex { get; private set; }
    #endregion

    #region Methods
    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
    }

    public void Bind(
        InventoryItemViewModel item, 
        int slotIndex)
    {
        SlotIndex = slotIndex;
        icon.sprite = item.Item.icon;
        quantityText.text = item.Quantity > 1 ? item.Quantity.ToString() : "";
    }

    public void OnBeginDrag(
        PointerEventData eventData)
    {
        originalParent = transform.parent;
        wasDropped = false;

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null)
        {
            transform.SetParent(canvas.transform, true);
        }
        else
        {
            transform.SetParent(transform.root, true);
        }

        SetPivotWithoutMoving(new Vector2(0.5f, 0.5f));

        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.8f;
    }

    public void OnDrag(
        PointerEventData eventData)
    {
        rectTransform.position = eventData.position;
    }

    public void OnEndDrag(
        PointerEventData eventData)
    {
        if (this == null) return; // Safety check in case a Presenter destroyed this frame-1

        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        Slot targetSlot = null;
        foreach (var result in results)
        {
            targetSlot = result.gameObject.GetComponentInParent<Slot>();
            if (targetSlot != null)
            {
                break;
            }
        }

        if (targetSlot != null && wasDropped)
        {
            // -- NATIVE UI VISUAL SWAP LOGIC --
            // This ensures the item snaps into place immediately.
            var originalSlot = originalParent.GetComponentInParent<Slot>();

            // Check if there is already an item sitting inside the target slot
            SlotItem itemInTarget = targetSlot.GetComponentInChildren<SlotItem>();

            // 1. Clear our original slot's reference temporarily
            if (originalSlot != null)
            {
                originalSlot.SetItemView(null);
            }

            // 2. If the destination already had an item, move it backwards into our original slot
            if (itemInTarget != null && itemInTarget != this && originalSlot != null)
            {
                originalSlot.SetItemView(itemInTarget);
            }

            // 3. Snap ourselves firmly into the new target slot
            targetSlot.SetItemView(this);
        }
        else
        {
            ReturnToOriginalParent();
        }

        SetPivotWithoutMoving(new Vector2(0f, 0f));
    }

    public void MarkAsDropped()
    {
        wasDropped = true;
    }

    private void ReturnToOriginalParent()
    {
        if (originalParent != null)
        {
            var slot = originalParent.GetComponentInParent<Slot>();
            if (slot != null)
            {
                slot.SetItemView(this);
            }
        }
    }

    private void SetPivotWithoutMoving(
        Vector2 newPivot)
    {
        Vector3 worldPos = rectTransform.position;
        rectTransform.pivot = newPivot;
        rectTransform.position = worldPos;
    }
    #endregion
}