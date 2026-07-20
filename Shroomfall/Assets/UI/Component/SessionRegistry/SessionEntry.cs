using Assets.UI.Screen.SessionRegistry;
using Assets.Utility;
using Contract.Enum.EntityDomain;
using System;
using TMPro;
using UnityEngine;

public class SessionEntry : MonoBehaviour
{
    #region Attributes
    [Header("Preview")]
    [SerializeField] private EntityPreviewView entityPreviewView;

    [Header("Texts")]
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
        SessionEntryModel model,
        int index)
    {
        sessionId = model.SessionId;
        sessionIdText.text = model.SessionId;
        entityPreviewView.Apply(model.Entity, model.SkinColor, EntityDirection.DOWN);
    }

    public void SetInteractable(
        bool interactable)
    {
        loadButton.interactable = interactable;
    }

    private void RefreshLocalizedText()
    {
        // Buttons
        loadButton.SetText(UILocalizationTable.Get("session-entry.btn-load"));
    }
    #endregion
}