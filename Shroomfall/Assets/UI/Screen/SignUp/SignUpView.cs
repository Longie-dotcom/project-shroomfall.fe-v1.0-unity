using System;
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
    [SerializeField] private Button signUpButton;

    [Header("Scroll")]
    [SerializeField] private ScrollCollector preferredLocaleScroll;

    [Header("Inputs")]
    [SerializeField] private TMP_InputField emailTextField;
    [SerializeField] private TMP_InputField passwordTextField;
    [SerializeField] private TMP_InputField nameTextField;
    #endregion

    #region Properties
    public event Action OnSignUpClicked;

    public event Action<string> OnEmailChanged;
    public event Action<string> OnPasswordChanged;
    public event Action<string> OnNameChanged;
    public event Action<string> OnPreferredLocaleChanged;
    #endregion

    #region Methods
    void Awake()
    {
        // Buttons
        signUpButton.onClick.AddListener(() => OnSignUpClicked?.Invoke());

        // Inputs
        emailTextField.onValueChanged.AddListener(v => OnEmailChanged?.Invoke(v));
        passwordTextField.onValueChanged.AddListener(v => OnPasswordChanged?.Invoke(v));
        nameTextField.onValueChanged.AddListener(v => OnNameChanged?.Invoke(v));
    }

    void Start()
    {

    }

    void Update()
    {

    }

    public void SetRegisterInteractable(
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
    #endregion
}
