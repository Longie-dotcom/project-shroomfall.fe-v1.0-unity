using Assets.State;
using Assets.UI.HUD.Characteristic;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HUDUtilsView : MonoBehaviour
{
    #region Attributes
    [Header("Buttons")]
    [SerializeField] private Button logoutButton;
    [SerializeField] private Button customizeCharacterButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button inventoryViewButton;
    [SerializeField] private Button characteristicButton;

    [Header("Panels")]
    [SerializeField] private CustomizeCharacterView customizeCharacterView;
    [SerializeField] private HUDSettingView settingView;
    [SerializeField] private InventoryView inventoryView;
    [SerializeField] private CharacteristicView characteristicView;
    #endregion

    #region Properties
    public event Action OnLogoutClicked;
    #endregion

    #region Methods
    void Awake()
    {
        logoutButton.onClick.AddListener(() => OnLogoutClicked?.Invoke());
        customizeCharacterButton.onClick.AddListener(() => Open(customizeCharacterView, customizeCharacterButton));
        settingButton.onClick.AddListener(() => Open(settingView, settingButton));
        inventoryViewButton.onClick.AddListener(() => Open(inventoryView, inventoryViewButton));
        characteristicButton.onClick.AddListener(() => Open(characteristicView, characteristicButton));
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && !IsTyping())
        {
            ToggleHUD();
        }
    }

    public void HandleUIState(UIState state)
    {
        gameObject.SetActive(state.ShowHUD);
    }

    private void Open(MonoBehaviour view, Button activeButton)
    {
        CloseAll();
        view.gameObject.SetActive(true);
        UpdateButtons(activeButton);
    }

    private void CloseAll()
    {
        customizeCharacterView.gameObject.SetActive(false);
        settingView.gameObject.SetActive(false);
        inventoryView.gameObject.SetActive(false);
        characteristicView.gameObject.SetActive(false);

        customizeCharacterButton.interactable = true;
        settingButton.interactable = true;
        inventoryViewButton.interactable = true;
        characteristicButton.interactable = true; 
    }

    private void UpdateButtons(Button activeButton)
    {
        customizeCharacterButton.interactable = customizeCharacterButton != activeButton;
        settingButton.interactable = settingButton != activeButton;
        inventoryViewButton.interactable = inventoryViewButton != activeButton;
        characteristicButton.interactable = characteristicButton != activeButton;
    }

    private void ToggleHUD()
    {
        bool isVisible = logoutButton.gameObject.activeSelf;

        if (isVisible)
        {
            CloseAll();
            SetButtonsVisible(false);
        }
        else
        {
            Open(inventoryView, inventoryViewButton);
            SetButtonsVisible(true);
        }
    }

    private void SetButtonsVisible(bool visible)
    {
        logoutButton.gameObject.SetActive(visible);
        customizeCharacterButton.gameObject.SetActive(visible);
        settingButton.gameObject.SetActive(visible);
        inventoryViewButton.gameObject.SetActive(visible);
        characteristicButton.gameObject.SetActive(visible);
    }

    private bool IsTyping()
    {
        if (EventSystem.current == null)
            return false;

        var selected = EventSystem.current.currentSelectedGameObject;
        if (selected == null)
            return false;

        return selected.GetComponent<TMP_InputField>() != null;
    }
    #endregion
}
