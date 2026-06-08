using Assets.UI.Screen.SessionRegistry;
using Assets.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SessionCreateView : MonoBehaviour
{
    #region Attributes
    [Header("Grids")]
    [SerializeField] private IconGridView playerGrid;
    [SerializeField] private IconGridView roomGrid;

    [Header("Buttons")]
    [SerializeField] private TextButton createButton;
    #endregion

    #region Properties
    public event Action OnCreateSession;
    public event Action<string> OnPlayerSelected;
    public event Action<string> OnRoomSelected;
    #endregion

    #region Methods
    private void Awake()
    {
        // Buttons
        createButton.onClick.AddListener(() => { OnCreateSession?.Invoke(); });
    }

    private void OnEnable()
    {
        RefreshLocalizedText();
    }

    public void SetVisible(
        bool visible)
    {
        gameObject.SetActive(visible);
    }

    public void BindPlayerIcons(
        List<IconSelectViewModel> players)
    {
        playerGrid.Bind(players);

        playerGrid.OnSelect += vm =>
        {
            OnPlayerSelected?.Invoke(vm.Id);
        };
    }

    public void BindRoomIcons(
        List<IconSelectViewModel> rooms)
    {
        roomGrid.Bind(rooms);

        roomGrid.OnSelect += vm =>
        {
            OnRoomSelected?.Invoke(vm.Id);
        };
    }

    private void RefreshLocalizedText()
    {
        // Buttons
        createButton.SetText(UILocalizationTable.Get("session-create.btn-create"));
    }
    #endregion
}