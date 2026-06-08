using Assets.Network.NetworkException;
using Assets.Service;
using Assets.State;
using Assets.UI.Enum;
using Assets.Utility;
using System;

namespace Assets.UI.Screen.SignIn
{
    public class SignInPresenter : IDisposable
    {
        #region Attributes
        private readonly UIService uiService;
        private readonly GameService gameService;
        private readonly SignInView signInView;

        private bool isEmailValid;
        private bool isPasswordValid;
        private string email;
        private string password;

        private bool disposed;
        #endregion

        #region Properties
        #endregion

        public SignInPresenter(
            UIService uiService,
            GameService gameService,
            SignInView signInView)
        {
            this.uiService = uiService;
            this.gameService = gameService;
            this.signInView = signInView;

            Bind();

            UpdateSignInButton();
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Outbound
            uiService.UIState.OnUIStateChanged -= OnUIStateChanged;

            // Inbound
            signInView.OnBackClicked -= OnBackClicked;
            signInView.OnSignInClicked -= OnSignInClicked;

            signInView.OnEmailChanged -= OnEmailChanged;
            signInView.OnPasswordChanged -= OnPasswordChanged;
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(SignInPresenter));

            // Outbound
            uiService.UIState.OnUIStateChanged += OnUIStateChanged;

            // Inbound
            signInView.OnBackClicked += OnBackClicked;
            signInView.OnSignInClicked += OnSignInClicked;

            signInView.OnEmailChanged += OnEmailChanged;
            signInView.OnPasswordChanged += OnPasswordChanged;
        }

        private void OnSignInClicked()
        {
            AsyncHelper.Run(async () =>
            {
                try
                {
                    await gameService.PlayerSignIn(email, password);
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
                        "Something went wrong. Please try again."
                    );
                }
            });
        }

        private void OnEmailChanged(string v)
        {
            email = v;

            isEmailValid = !string.IsNullOrWhiteSpace(email) && email.Contains("@");
            signInView.SetEmailValid(isEmailValid);

            UpdateSignInButton();
        }

        private void OnPasswordChanged(string v)
        {
            password = v;

            isPasswordValid = !string.IsNullOrWhiteSpace(password);
            signInView.SetPasswordValid(isPasswordValid);

            UpdateSignInButton();
        }

        private void UpdateSignInButton()
        {
            bool canSignIn = 
                isEmailValid && 
                isPasswordValid;

            signInView.SetSignInInteractable(canSignIn);
        }

        private void OnUIStateChanged(
            UIState state)
        {
            signInView.SetVisible(state.ShowSignIn);
        }

        private void OnBackClicked()
        {
            gameService.PopPhase();
        }
        #endregion
    }
}
