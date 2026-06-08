using Assets.Utility;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopUpView : MonoBehaviour
{
    #region Attributes
    [Header("Icons")]
    [SerializeField] private Sprite errorIcon;
    [SerializeField] private Sprite informationIcon;
    [SerializeField] private Sprite questionIcon;
    [SerializeField] private Image icon;

    [Header("Buttons")]
    [SerializeField] private TextButton okButton;

    [Header("TextField")]
    [SerializeField] private TMP_Text text;
    #endregion

    #region Properties
    public event Action OnOkClicked;
    #endregion

    #region Methods
    void Awake()
    {
        // Buttons
        okButton.onClick.AddListener(() => OnOkClicked?.Invoke());
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void ShowInformation()
    {
        gameObject.SetActive(true);
        icon.sprite = informationIcon;

        RefreshLocalizedText();
    }

    public void ShowError()
    {
        gameObject.SetActive(true);
        icon.sprite = errorIcon;

        RefreshLocalizedText();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void SetMessage(string message)
    {
        text.text = message;
    }

    private void RefreshLocalizedText()
    {
        okButton.SetText(UILocalizationTable.Get("popup.btn-ok"));
    }
    #endregion
}
