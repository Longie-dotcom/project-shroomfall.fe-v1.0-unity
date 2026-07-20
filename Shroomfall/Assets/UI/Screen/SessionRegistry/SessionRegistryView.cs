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
    [Header("Background")]
    [SerializeField] private GameObject background;

    [Header("Sub Views")]
    [SerializeField] private SessionList sessionList;
    [SerializeField] private SessionCreate sessionCreate;

    [Header("Labels")]
    [SerializeField] private TMP_Text viewLabel;

    [Header("Buttons")]
    [SerializeField] private Button backButton;

    [Header("Selector")]
    [SerializeField] private Selector tabSelector;

    [Header("Tab Configuration Icons")]
    [SerializeField] private Sprite listTabIcon;
    [SerializeField] private Sprite createTabIcon;

    private List<IconSelectModel> tabModels;
    #endregion

    #region Properties
    public event Action OnBackClicked;
    public event Action OnListViewShowned;
    public event Action OnCreateViewShowned;
    public event Action<string> OnLoadSessionRequested;
    public event Action OnCreateSessionRequested;
    public event Action<string, bool> OnRoomSelected;
    #endregion

    #region Methods
    private void Awake()
    {
        // Buttons
        backButton.onClick.AddListener(() => { OnBackClicked?.Invoke(); });

        // Selectors
        tabSelector.Mode = SelectionMode.Single;
        tabSelector.OnItemToggled += HandleTabChanged;

        // Forward list events
        sessionList.OnLoadSession += (string id) => OnLoadSessionRequested?.Invoke(id);

        // Forward create events
        sessionCreate.OnCreateSession += () => OnCreateSessionRequested?.Invoke();
        sessionCreate.OnRoomSelectionChanged += (string id, bool isSelected) => OnRoomSelected?.Invoke(id, isSelected);
    }

    public void SetVisible(
        bool visible)
    {
        background.SetActive(visible);
        gameObject.SetActive(visible);
        if (visible)
        {
            // Initialize or update tab data structures
            InitializeTabs();
            tabSelector.Bind(tabModels, "list");

            RefreshLocalizedText();
            ShowListView();
        }
    }

    public void RenderSessions(
        List<SessionEntryModel> models)
    {
        sessionList.SetSessions(models);
    }

    public void RenderCreateIcons(
        List<IconSelectModel> rooms)
    {
        sessionCreate.BindRoomIcons(rooms);
    }

    public void SetInteractable(
        bool interactable)
    {
        sessionList.SetInteractable(interactable);
        sessionCreate.SetInteractable(interactable);
    }

    private void ShowListView()
    {
        sessionList.SetVisible(true);
        sessionCreate.SetVisible(false);
        OnListViewShowned?.Invoke();
    }

    private void ShowCreateView()
    {
        sessionList.SetVisible(false);
        sessionCreate.SetVisible(true);
        OnCreateViewShowned?.Invoke();
    }

    private void HandleTabChanged(
        IconSelectModel selectedItem,
        bool isSelected)
    {
        if (!isSelected) return;

        switch (selectedItem.Id)
        {
            case "list":
                ShowListView();
                break;
            case "create":
                ShowCreateView();
                break;
        }
    }

    private void InitializeTabs()
    {
        tabModels = new List<IconSelectModel>
        {
            new IconSelectModel { Id = "list", Icon = listTabIcon, Name = UILocalizationTable.Get("session-registry.btn-list") },
            new IconSelectModel { Id = "create", Icon = createTabIcon, Name = UILocalizationTable.Get("session-registry.btn-create") }
        };
    }

    private void RefreshLocalizedText()
    {
        // Labels
        viewLabel.text = UILocalizationTable.Get("session-registry.label-view");
    }
    #endregion
}