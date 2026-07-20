using Assets.Utility;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingMenuView : MonoBehaviour
{
    #region Attributes
    [Header("Selector")]
    [SerializeField] private Selector localeSelector;

    [Header("Buttons")]
    [SerializeField] private Button backButton;
    [SerializeField] private Button smallScreenButton;
    [SerializeField] private Button mediumScreenButton;
    [SerializeField] private Button fullScreenButton;

    [Header("Labels")]
    [SerializeField] private TMP_Text screenSizeLabel;
    [SerializeField] private TMP_Text localeLabel;
    #endregion

    #region Properties
    public event Action OnBackClicked;
    public event Action OnSmallScreenClicked;
    public event Action OnMediumScreenClicked;
    public event Action OnFullScreenClicked;
    public event Action<string, bool> OnLocaleSelectionChanged;
    public event Action OnSettingMenuShown;
    #endregion

    #region Methods
    private void Awake()
    {
        // Buttons
        backButton.onClick.AddListener(() => { OnBackClicked?.Invoke(); });
        smallScreenButton.onClick.AddListener(() => { OnSmallScreenClicked?.Invoke(); });
        mediumScreenButton.onClick.AddListener(() => { OnMediumScreenClicked?.Invoke(); });
        fullScreenButton.onClick.AddListener(() => { OnFullScreenClicked?.Invoke(); });
    }

    public void SetVisible(
        bool visible)
    {
        gameObject.SetActive(visible);

        if (visible)
        {
            OnSettingMenuShown?.Invoke();
            RefreshLocalizedText();
        }
    }

    public void BindLocaleIcons(
        List<IconSelectModel> locale,
        string currentLocale)
    {
        localeSelector.Bind(locale, currentLocale);
        localeSelector.OnItemToggled += (model, isSelected) => OnLocaleSelectionChanged?.Invoke(model.Id, isSelected);
    }

    public void SetInteractable(
        bool interactable)
    {
        backButton.interactable = interactable;
        smallScreenButton.interactable = interactable;
        mediumScreenButton.interactable = interactable;
        fullScreenButton.interactable = interactable;
    }

    private void RefreshLocalizedText()
    {
        // Labels
        screenSizeLabel.text = UILocalizationTable.Get("setting-menu.label-screen-size");
        localeLabel.text = UILocalizationTable.Get("setting-menu.label-locale");
    }
    #endregion
}
