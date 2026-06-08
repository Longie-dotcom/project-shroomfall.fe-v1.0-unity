using Assets.UI.Screen.SessionRegistry;
using Assets.Utility;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SessionRegistryView : MonoBehaviour
{
    #region Attributes
    [Header("Sub Views")]
    [SerializeField] private SessionListView sessionListView;
    [SerializeField] private SessionCreateView sessionCreateView;

    [Header("Label")]
    [SerializeField] private TMP_Text titleLabel;

    [Header("Buttons")]
    [SerializeField] private Button backButton;
    [SerializeField] private TextButton showListButton;
    [SerializeField] private TextButton showCreateButton;
    #endregion

    #region Properties
    public event Action OnBackClicked;
    public event Action<string> OnLoadSessionRequested;
    public event Action OnListViewShowned;
    public event Action OnCreateSessionRequested;
    public event Action OnCreateViewShowned;
    public event Action<string> OnPlayerSelected;
    public event Action<string> OnRoomSelected;
    #endregion

    #region Methods
    private void Awake()
    {
        // Buttons
        backButton.onClick.AddListener(() => { OnBackClicked?.Invoke(); });
        showListButton.onClick.AddListener(() => { ShowListView(); });
        showCreateButton.onClick.AddListener(() => { ShowCreateView(); });

        // Forward list events
        sessionListView.OnLoadSession += HandleLoadSession;

        // Forward create events
        sessionCreateView.OnCreateSession += HandleCreateSession;
        sessionCreateView.OnPlayerSelected += HandlePlayerSelected;
        sessionCreateView.OnRoomSelected += HandleRoomSelected;
    }

    public void SetVisible(
        bool visible)
    {
        gameObject.SetActive(visible);

        if (visible)
        {
            RefreshLocalizedText();
            ShowListView();
        }
    }

    public void ShowListView()
    {
        sessionListView.SetVisible(true);
        sessionCreateView.SetVisible(false);
        
        OnListViewShowned?.Invoke();
    }

    public void ShowCreateView()
    {
        sessionListView.SetVisible(false);
        sessionCreateView.SetVisible(true);

        OnCreateViewShowned?.Invoke();
    }

    public void RenderSessions(
        List<SessionEntryViewModel> models)
    {
        sessionListView.SetSessions(models);
    }

    public void RenderCreateIcons(
        List<IconSelectViewModel> players,
        List<IconSelectViewModel> rooms)
    {
        sessionCreateView.BindRoomIcons(rooms);
        sessionCreateView.BindPlayerIcons(players);
    }

    private void HandleLoadSession(string sessionId)
    {
        OnLoadSessionRequested?.Invoke(sessionId);
    }

    private void HandleCreateSession()
    {
        OnCreateSessionRequested?.Invoke();
    }

    private void HandlePlayerSelected(string playerId)
    {
        OnPlayerSelected?.Invoke(playerId);
    }

    private void HandleRoomSelected(string roomId)
    {
        OnRoomSelected?.Invoke(roomId);
    }

    private void RefreshLocalizedText()
    {
        // Labels
        titleLabel.text = UILocalizationTable.Get("session-registry.label-title");

        // Buttons
        showListButton.SetText(UILocalizationTable.Get("session-registry.btn-list"));
        showCreateButton.SetText(UILocalizationTable.Get("session-registry.btn-create"));
    }
    #endregion
}