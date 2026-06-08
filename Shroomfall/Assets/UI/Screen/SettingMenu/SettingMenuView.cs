using Assets.Utility;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingMenuView : MonoBehaviour
{
    #region Attributes
    [Header("Buttons")]
    [SerializeField] private Button backButton;
    [SerializeField] private Button smallScreenButton;
    [SerializeField] private Button mediumScreenButton;
    [SerializeField] private Button fullScreenButton;

    [Header("Labels")]
    [SerializeField] private TMP_Text screenSizeLabel;
    #endregion

    #region Properties
    public event Action OnBackClicked;
    public event Action OnSmallScreenClicked;
    public event Action OnMediumScreenClicked;
    public event Action OnFullScreenClicked;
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

        if (visible) RefreshLocalizedText();
    }

    private void RefreshLocalizedText()
    {
        // Labels
        screenSizeLabel.text = UILocalizationTable.Get("setting-menu.label-screen-size");
    }
    #endregion
}
