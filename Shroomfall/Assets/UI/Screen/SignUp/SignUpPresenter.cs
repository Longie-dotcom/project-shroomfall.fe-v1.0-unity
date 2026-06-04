using Assets.Network.NetworkException;
using Assets.Service;
using Assets.UI.Enum;
using Assets.Utility;
using System;

namespace Assets.UI.Menu.SignUp
{
    public class SignUpPresenter : IDisposable
    {
        #region Attributes
        private readonly UIService uiService;
        private readonly GameService gameService;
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
            SignUpView signUpView)
        {
            this.uiService = uiService;
            this.gameService = gameService;
            this.signUpView = signUpView;

            Bind();
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Inbound
            signUpView.OnSignUpClicked -= OnSignUpClicked;

            signUpView.OnEmailChanged -= OnEmailChanged;
            signUpView.OnPasswordChanged -= OnPasswordChanged;
            signUpView.OnNameChanged -= OnNameChanged;

            // Outbound
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(SignUpPresenter));

            // Inbound
            signUpView.OnSignUpClicked += OnSignUpClicked;

            signUpView.OnEmailChanged += OnEmailChanged;
            signUpView.OnPasswordChanged += OnPasswordChanged;
            signUpView.OnNameChanged += OnNameChanged;

            // Outbound
        }

        #region Buttons
        private void OnSignUpClicked()
        {
            AsyncHelper.Run(async () =>
            {
                try
                {
                    // Request registration
                    await gameService.PlayerSignUp(email, password, name, preferredLocale);

                    // Show success and return to login view
                    uiService.ShowPopUp(
                        PopUpType.Information,
                        "Registration successful!"
                    );

                    gameService.PopPhase();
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
        #endregion

        #region Inputs
        private void OnEmailChanged(string v)
        {
            email = v;
            ValidateEmail();
            UpdateRegisterButton();
        }

        private void OnPasswordChanged(string v)
        {
            password = v;
            ValidatePassword();
            UpdateRegisterButton();
        }

        private void OnNameChanged(string v)
        {
            name = v;
            ValidateName();
            UpdateRegisterButton();
        }

        private void OnPreferredLocaleChanged(string v)
        {
            preferredLocale = v;
            ValidatePreferredLocale();
            UpdateRegisterButton();
        }
        #endregion
        #endregion

        #region Private Helpers
        private void UpdateRegisterButton()
        {
            bool canRegister =
                isEmailValid &&
                isPasswordValid &&
                isNameValid &&
                isPreferredLocaleValid;

            signUpView.SetRegisterInteractable(canRegister);
        }

        private void ValidateEmail()
        {
            isEmailValid = !string.IsNullOrWhiteSpace(email) && email.Contains("@");
            signUpView.SetEmailValid(isEmailValid);
        }

        private void ValidatePassword()
        {
            isPasswordValid = !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
            signUpView.SetPasswordValid(isPasswordValid);
        }

        private void ValidateName()
        {
            isNameValid = !string.IsNullOrWhiteSpace(name);
            signUpView.SetNameValid(isNameValid);
        }

        private void ValidatePreferredLocale()
        {
            isPreferredLocaleValid = !string.IsNullOrWhiteSpace(preferredLocale);
            signUpView.SetPreferredLocaleValid(isPreferredLocaleValid);
        }
        #endregion
    }
}
