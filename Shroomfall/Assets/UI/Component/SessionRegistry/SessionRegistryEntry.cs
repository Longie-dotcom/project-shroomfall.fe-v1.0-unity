using Assets.UI.Screen.SessionRegistry;
using Assets.Utility;
using System;
using TMPro;
using UnityEngine;

public class SessionEntryView : MonoBehaviour
{
    #region Attributes
    [Header("Preview")]
    [SerializeField] private PlayerVisualUI playerVisual;

    [Header("Texts")]
    [SerializeField] private TMP_Text sessionNameText;
    [SerializeField] private TMP_Text sessionIdText;

    [Header("Buttons")]
    [SerializeField] private TextButton loadButton;

    private string sessionId;
    #endregion

    #region Properties
    public event Action<string> OnLoadClicked;
    #endregion

    #region Methods
    private void Awake()
    {
        // Buttons
        loadButton.onClick.AddListener(() =>
        {
            if (!string.IsNullOrEmpty(sessionId))
                OnLoadClicked?.Invoke(sessionId);
        });
    }

    private void OnEnable()
    {
        RefreshLocalizedText();
    }

    public void Bind(
        SessionEntryViewModel model,
        int index)
    {
        sessionId = model.SessionId;

        sessionNameText.text =
            $"{UILocalizationTable.Get("session-entry.label-session")} {index + 1}";

        sessionIdText.text = model.SessionId;

        playerVisual.SetAppearance(
            model.SkinSprite,
            model.SkinColor,
            model.HairSprite,
            model.HairColor,
            model.EyesSprite,
            model.ShirtSprite,
            model.PantSprite,
            model.PantColor
        );
    }

    private void RefreshLocalizedText()
    {
        // Buttons
        loadButton.SetText(UILocalizationTable.Get("session-entry.btn-load"));
    }
    #endregion
}