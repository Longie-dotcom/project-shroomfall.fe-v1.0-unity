using Assets.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SessionCreate : MonoBehaviour
{
    #region Attributes
    [Header("Selectors")]
    [SerializeField] private Selector roomSelector;

    [Header("Buttons")]
    [SerializeField] private TextButton createButton;
    #endregion

    #region Properties
    public event Action OnCreateSession;
    public event Action<string, bool> OnRoomSelectionChanged;
    #endregion

    #region Methods
    private void Awake()
    {
        // Buttons
        createButton.onClick.AddListener(() => { OnCreateSession?.Invoke(); });
    }

    public void SetVisible(
        bool visible)
    {
        gameObject.SetActive(visible);
        if (visible) RefreshLocalizedText();
    }

    public void BindRoomIcons(
        List<IconSelectModel> rooms)
    {
        roomSelector.Bind(rooms);
        roomSelector.OnItemToggled += (model, isSelected) => OnRoomSelectionChanged?.Invoke(model.Id, isSelected);
    }

    public void SetInteractable(
        bool interactable)
    {
        createButton.interactable = interactable;
    }

    private void RefreshLocalizedText()
    {
        // Buttons
        createButton.SetText(UILocalizationTable.Get("session-create.btn-create"));
    }
    #endregion
}