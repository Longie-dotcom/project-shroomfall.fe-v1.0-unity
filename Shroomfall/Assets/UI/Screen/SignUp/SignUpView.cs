using Assets.Utility;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SignUpView : MonoBehaviour
{
    #region Attributes
    [Header("Icons")]
    [SerializeField] private Sprite tickIcon;
    [SerializeField] private Sprite crossIcon;

    [SerializeField] private Image emailWarnIcon;
    [SerializeField] private Image passwordWarnIcon;
    [SerializeField] private Image nameWarnIcon;
    [SerializeField] private Image preferredLocaleWarnIcon;

    [Header("Buttons")]
    [SerializeField] private Button backButton;
    [SerializeField] private TextButton signUpButton;

    [Header("Scroll")]
    [SerializeField] private ScrollCollector preferredLocaleScroll;

    [Header("Headers")]
    [SerializeField] private TMP_Text viewHeader;
    [SerializeField] private TMP_Text emailHeader;
    [SerializeField] private TMP_Text passwordHeader;
    [SerializeField] private TMP_Text nameHeader;
    [SerializeField] private TMP_Text preferredLocaleHeader;

    [Header("Placeholders")]
    [SerializeField] private TMP_Text emailPlaceholder;
    [SerializeField] private TMP_Text passwordPlaceholder;
    [SerializeField] private TMP_Text namePlaceholder;

    [Header("Inputs")]
    [SerializeField] private TMP_InputField emailTextField;
    [SerializeField] private TMP_InputField passwordTextField;
    [SerializeField] private TMP_InputField nameTextField;
    #endregion

    #region Properties
    public event Action OnBackClicked;
    public event Action OnSignUpClicked;

    public event Action<string> OnEmailChanged;
    public event Action<string> OnPasswordChanged;
    public event Action<string> OnNameChanged;
    public event Action<string> OnPreferredLocaleChanged;
    #endregion

    #region Methods
    private void Awake()
    {
        // Buttons
        backButton.onClick.AddListener(() => { OnBackClicked?.Invoke(); });
        signUpButton.onClick.AddListener(() => { OnSignUpClicked?.Invoke(); });

        // Inputs
        emailTextField.onValueChanged.AddListener(v => OnEmailChanged?.Invoke(v));
        passwordTextField.onValueChanged.AddListener(v => OnPasswordChanged?.Invoke(v));
        nameTextField.onValueChanged.AddListener(v => OnNameChanged?.Invoke(v));
        preferredLocaleScroll.OnValueChanged += v => OnPreferredLocaleChanged?.Invoke(v); 
    }

    public void SetVisible(
        bool visible)
    {
        gameObject.SetActive(visible);

        if (visible) RefreshLocalizedText();
    }

    public void SetSignUpInteractable(
        bool value)
    {
        signUpButton.interactable = value;
    }

    public void SetEmailValid(
        bool isValid)
    {
        emailWarnIcon.enabled = true;
        emailWarnIcon.sprite = isValid ? tickIcon : crossIcon;
    }

    public void SetPasswordValid(
        bool isValid)
    {
        passwordWarnIcon.enabled = true;
        passwordWarnIcon.sprite = isValid ? tickIcon : crossIcon;
    }

    public void SetNameValid(
        bool isValid)
    {
        nameWarnIcon.enabled = true;
        nameWarnIcon.sprite = isValid ? tickIcon : crossIcon;
    }

    public void SetPreferredLocaleValid(
        bool isValid)
    {
        preferredLocaleWarnIcon.enabled = true;
        preferredLocaleWarnIcon.sprite = isValid ? tickIcon : crossIcon;
    }

    public void SetLocaleValues(List<ScrollValue> values)
    {
        preferredLocaleScroll.SetValues(values);
    }

    private void RefreshLocalizedText()
    {
        // Buttons
        signUpButton.SetText(UILocalizationTable.Get("sign-up.btn-signup"));

        // Inputs
        emailPlaceholder.text = UILocalizationTable.Get("sign-up.placeholder-email");
        passwordPlaceholder.text = UILocalizationTable.Get("sign-up.placeholder-password");
        namePlaceholder.text = UILocalizationTable.Get("sign-up.placeholder-name");

        // Headers
        viewHeader.text = UILocalizationTable.Get("sign-up.header");
        emailHeader.text = UILocalizationTable.Get("sign-up.header-email");
        passwordHeader.text = UILocalizationTable.Get("sign-up.header-password");
        nameHeader.text = UILocalizationTable.Get("sign-up.header-name");
        preferredLocaleHeader.text = UILocalizationTable.Get("sign-up.header-preferred-locale");
    }
    #endregion
}
