using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TextButtonBehaviour : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [SerializeField] private Button button;
    [SerializeField] private ButtonHoverFX hoverFX;
    [SerializeField] private ManualThreeSliceFrame background;

    public void OnPointerEnter(
        PointerEventData eventData)
    {
        if (button.interactable)
            hoverFX.Hover(true);
    }

    public void OnPointerExit(
        PointerEventData eventData)
    {
        hoverFX.Hover(false);
        background.SetPressed(false);
    }

    public void OnPointerDown(
        PointerEventData eventData)
    {
        if (button.interactable)
            background.SetPressed(true);
    }

    public void OnPointerUp(
        PointerEventData eventData)
    {
        background.SetPressed(false);
    }
}