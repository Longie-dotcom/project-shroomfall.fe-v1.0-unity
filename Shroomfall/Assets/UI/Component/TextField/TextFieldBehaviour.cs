using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class TextFieldBehaviour : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private ButtonHoverFX hoverFX;
    [SerializeField] private ManualThreeSliceFrame background;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (inputField.interactable)
            hoverFX.Hover(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hoverFX.Hover(false);
        background.SetPressed(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (inputField.interactable)
            background.SetPressed(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        background.SetPressed(false);
    }
}