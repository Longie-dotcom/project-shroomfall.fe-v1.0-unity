using Assets.UI.Screen.SessionRegistry;
using System;
using UnityEngine;
using UnityEngine.UI;

public class IconItemView : MonoBehaviour
{
    #region Attributes
    [SerializeField] private Image icon;

    [Header("Frames")]
    [SerializeField] private GameObject hoverFrame;
    [SerializeField] private GameObject selectFrame;

    [SerializeField] private Button button;

    private bool isSelected;
    #endregion

    #region Properties
    public event Action OnSelect;
    public event Action OnHoverEnter;

    public bool IsSelected => isSelected;
    #endregion

    #region Methods
    public void Bind(
        IconSelectViewModel m)
    {
        icon.sprite = m.Icon;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(HandleClick);

        SetSelected(false);
        SetHover(false);
    }

    private void HandleClick()
    {
        OnSelect?.Invoke();
    }

    public void SetHover(
        bool state)
    {
        hoverFrame.SetActive(state);

        if (state)
            OnHoverEnter?.Invoke();
    }

    public void SetSelected(
        bool state)
    {
        isSelected = state;
        selectFrame.SetActive(state);
    }
    #endregion
}