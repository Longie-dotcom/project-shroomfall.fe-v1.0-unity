using Assets.State;
using Assets.UI.Abstract;
using Assets.UI.HUD.Characteristic;
using Assets.Utility;
using System;
using UnityEngine;
using UnityEngine.UI;

public class HUDUtilsView : MonoBehaviour
{
    #region Attributes
    [Header("Buttons")]
    [SerializeField] private TextButton quitButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button customizeButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button inventoryViewButton;
    [SerializeField] private Button characteristicButton;

    [Header("Panels")]
    [SerializeField] private CustomizeView customizeView;
    [SerializeField] private HUDSettingView settingView;
    [SerializeField] private InventoryView inventoryView;
    [SerializeField] private CharacteristicView characteristicView;

    private IHUDView currentView;
    #endregion

    #region Properties
    public bool IsHUDOpen => closeButton.gameObject.activeSelf;

    public event Action OnQuitClicked;
    #endregion

    #region Methods
    private void Awake()
    {
        quitButton.onClick.AddListener(() => OnQuitClicked?.Invoke());
        closeButton.onClick.AddListener(() => Close());
        customizeButton.onClick.AddListener(() => Open(customizeView, customizeButton));
        settingButton.onClick.AddListener(() => Open(settingView, settingButton));
        inventoryViewButton.onClick.AddListener(() => Open(inventoryView, inventoryViewButton));
        characteristicButton.onClick.AddListener(() => Open(characteristicView, characteristicButton));
    }

    private void OnEnable()
    {
        RefreshLocalizedText();
    }

    public void HandleUIState(
        UIState state)
    {
        gameObject.SetActive(state.ShowHUD);
    }

    private void Open(
        IHUDView view,
        Button activeButton)
    {
        Close();

        currentView = view;
        currentView.Show();

        UpdateButtons(activeButton);
        SetButtonsVisible(true);
    }

    private void Close()
    {
        currentView?.Hide();
        currentView = null;

        customizeButton.interactable = true;
        settingButton.interactable = true;
        inventoryViewButton.interactable = true;
        characteristicButton.interactable = true;

        SetButtonsVisible(false);
    }

    private void UpdateButtons(
        Button activeButton)
    {
        customizeButton.interactable = customizeButton != activeButton;
        settingButton.interactable = settingButton != activeButton;
        inventoryViewButton.interactable = inventoryViewButton != activeButton;
        characteristicButton.interactable = characteristicButton != activeButton;
    }

    public void ToggleHUD()
    {
        if (closeButton.gameObject.activeSelf)
        {
            Close();
        }
        else
        {
            Open(inventoryView, inventoryViewButton);
        }
    }

    private void SetButtonsVisible(
        bool visible)
    {
        closeButton.gameObject.SetActive(visible);
        customizeButton.gameObject.SetActive(visible);
        settingButton.gameObject.SetActive(visible);
        inventoryViewButton.gameObject.SetActive(visible);
        characteristicButton.gameObject.SetActive(visible);
    }

    private void RefreshLocalizedText()
    {
        // Button
        quitButton.SetText(UILocalizationTable.Get("hud-utils.btn-quit"));
    }
    #endregion
}
