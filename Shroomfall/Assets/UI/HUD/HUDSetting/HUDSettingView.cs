using Assets.Service.Enum;
using Assets.UI.Abstract;
using Assets.UI.Model;
using Assets.Utility;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUDSettingView : MonoBehaviour, IHUDView
{
    #region Attributes
    [Header("Root")]
    [SerializeField] private GameObject root;

    [Header("Selector")]
    [SerializeField] private Selector localeSelector;
    [SerializeField] private Selector screenSelector;

    [Header("Screen Icons")]
    [SerializeField] private Sprite smallScreenIcon;
    [SerializeField] private Sprite mediumScreenIcon;
    [SerializeField] private Sprite fullScreenIcon;

    [Header("Labels")]
    [SerializeField] private TMP_Text screenLabel;
    [SerializeField] private TMP_Text localeLabel;
    #endregion

    #region Properties
    public event Action OnShown;
    public event Action<string, bool> OnScreenSelectionChanged;
    public event Action<string, bool> OnLocaleSelectionChanged;
    #endregion

    #region Methods
    public void Show()
    {
        root.SetActive(true);
        RefreshLocalizedText();
        OnShown?.Invoke();
    }

    public void Hide()
    {
        root.SetActive(false);
    }

    public void BindScreenSelector(
        string currentScreen)
    {
        var screens = new List<IconModel>
        {
            new()
            {
                Id = ScreenPreset.Small.ToString(),
                Icon = smallScreenIcon,
                Name = "Small Screen",
                Description = "1280 x 720"
            },

            new()
            {
                Id = ScreenPreset.Medium.ToString(),
                Icon = mediumScreenIcon,
                Name = "Medium Screen",
                Description = "1600 x 900"
            },

            new()
            {
                Id = ScreenPreset.Full.ToString(),
                Icon = fullScreenIcon,
                Name = "Fullscreen",
                Description = "1920 x 1080"
            }
        };

        screenSelector.Bind(screens, currentScreen);
        screenSelector.OnItemToggled += (model, isSelected) => OnScreenSelectionChanged?.Invoke(model.Id, isSelected);
    }

    public void BindLocaleIcons(
        List<IconModel> locale,
        string currentLocale)
    {
        localeSelector.Bind(locale, currentLocale);
        localeSelector.OnItemToggled += (model, isSelected) => { OnLocaleSelectionChanged?.Invoke(model.Id, isSelected); RefreshLocalizedText(); };
    }

    private void RefreshLocalizedText()
    {
        // Labels
        screenLabel.text = UILocalizationTable.Get("hud-setting.label-screen");
        localeLabel.text = UILocalizationTable.Get("hud-setting.label-locale");
    }
    #endregion
}
