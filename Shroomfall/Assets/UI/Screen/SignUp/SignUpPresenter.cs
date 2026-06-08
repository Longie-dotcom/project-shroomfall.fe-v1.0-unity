using Assets.Network.NetworkException;
using Assets.Service;
using Assets.State;
using Assets.UI.Enum;
using Assets.Utility;
using System;
using System.Collections.Generic;

namespace Assets.UI.Screen.SignUp
{
    public class SignUpPresenter : IDisposable
    {
        #region Attributes
        private readonly UIService uiService;
        private readonly GameService gameService;
        private readonly DefinitionService definitionService;
        private readonly SignUpView signUpView;

        private bool isEmailValid;
        private bool isPasswordValid;
        private bool isNameValid;
        private bool isPreferredLocaleValid;
        private string email;
        private string password;
        private string name;
        private string preferredLocale;

        private bool disposed;
        #endregion

        #region Properties
        #endregion

        public SignUpPresenter(
            UIService uiService,
            GameService gameService,
            DefinitionService definitionService,
            SignUpView signUpView)
        {
            this.uiService = uiService;
            this.gameService = gameService;
            this.definitionService = definitionService;
            this.signUpView = signUpView;

            Bind();

            UpdateRegisterButton();
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Outbound
            uiService.UIState.OnUIStateChanged -= OnUIStateChanged;

            // Inbound
            signUpView.OnBackClicked -= OnBackClicked;
            signUpView.OnSignUpClicked -= OnSignUpClicked;

            signUpView.OnEmailChanged -= OnEmailChanged;
            signUpView.OnPasswordChanged -= OnPasswordChanged;
            signUpView.OnNameChanged -= OnNameChanged;
            signUpView.OnPreferredLocaleChanged -= OnPreferredLocaleChanged;
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(SignUpPresenter));

            // Outbound
            uiService.UIState.OnUIStateChanged += OnUIStateChanged;

            // Inbound
            signUpView.OnBackClicked += OnBackClicked;
            signUpView.OnSignUpClicked += OnSignUpClicked;

            signUpView.OnEmailChanged += OnEmailChanged;
            signUpView.OnPasswordChanged += OnPasswordChanged;
            signUpView.OnNameChanged += OnNameChanged;
            signUpView.OnPreferredLocaleChanged += OnPreferredLocaleChanged;
        }

        private void OnSignUpClicked()
        {
            AsyncHelper.Run(async () =>
            {
                try
                {
                    await gameService.PlayerSignUp(email, password, name, preferredLocale);
                }
                catch (AuthException ex)
                {
                    uiService.ShowPopUp(
                        PopUpType.Error,
                        ex.Message
                    );
                }
                catch (Exception)
                {
                    uiService.ShowPopUp(
                        PopUpType.Error,
                        "Unexpected error. Please try again."
                    );
                }
            });
        }

        private void OnEmailChanged(string v)
        {
            email = v;

            isEmailValid = !string.IsNullOrWhiteSpace(email) && email.Contains("@");
            signUpView.SetEmailValid(isEmailValid);

            UpdateRegisterButton();
        }

        private void OnPasswordChanged(string v)
        {
            password = v;
            
            isPasswordValid = !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
            signUpView.SetPasswordValid(isPasswordValid);

            UpdateRegisterButton();
        }

        private void OnNameChanged(string v)
        {
            name = v;
            
            isNameValid = !string.IsNullOrWhiteSpace(name);
            signUpView.SetNameValid(isNameValid);

            UpdateRegisterButton();
        }

        private void OnPreferredLocaleChanged(string v)
        {
            preferredLocale = v;

            isPreferredLocaleValid = !string.IsNullOrWhiteSpace(preferredLocale);
            signUpView.SetPreferredLocaleValid(isPreferredLocaleValid);

            UpdateRegisterButton();
        }

        private void UpdateRegisterButton()
        {
            bool canRegister =
                isEmailValid &&
                isPasswordValid &&
                isNameValid &&
                isPreferredLocaleValid;

            signUpView.SetSignUpInteractable(canRegister);
        }

        private void OnUIStateChanged(UIState state)
        {
            signUpView.SetVisible(state.ShowSignUp);

            if (state.ShowSignUp)
            {
                LoadLocales();
            }
        }

        private void OnBackClicked()
        {
            gameService.PopPhase();
        }

        private void LoadLocales()
        {
            AsyncHelper.Run(async () =>
            {
                try
                {
                    var locales = await definitionService.FetchLocales();

                    var scrollValues = new List<ScrollValue>();

                    foreach (var locale in locales.Locales)
                    {
                        scrollValues.Add(new ScrollValue
                        {
                            ID = locale.Code,
                            Name = locale.Name
                        });
                    }

                    signUpView.SetLocaleValues(scrollValues);

                    // default select first
                    if (scrollValues.Count > 0)
                    {
                        preferredLocale = scrollValues[0].ID;
                    }
                }
                catch (Exception ex)
                {
                    GameLogger.Error(Channel.Network, ex.Message);

                    uiService.ShowPopUp(
                        PopUpType.Error,
                        "Failed to load languages."
                    );
                }
            });
        }
        #endregion
    }
}
