using Assets.Network.NetworkException;
using Assets.Service;
using Assets.Service.Enum;
using Assets.State;
using Assets.UI.Enum;
using Assets.Utility;
using System;
using UnityEngine;

namespace Assets.UI.Screen.SettingMenu
{
    public class MainMenuPresenter
    {
        #region Attributes
        private readonly GameService gameService;
        private readonly UIService uiService;
        private readonly MainMenuView mainMenuView;

        private bool disposed;
        #endregion

        #region Properties
        #endregion

        public MainMenuPresenter(
            GameService gameService,
            UIService uiService,
            MainMenuView mainMenuView)
        {
            this.gameService = gameService;
            this.uiService = uiService;
            this.mainMenuView = mainMenuView;

            Bind();
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Outbound
            uiService.UIState.OnUIStateChanged -= OnUIStateChanged;

            // Inbound
            mainMenuView.OnSteamAuthClicked -= OnSteamAuthClicked;
            mainMenuView.OnSignInClicked -= OnSignInClicked;
            mainMenuView.OnSignUpClicked -= OnSignUpClicked;
            mainMenuView.OnSettingClicked -= OnSettingClicked;
            mainMenuView.OnQuitClicked -= OnQuitClicked;
            mainMenuView.OnInstagramClicked -= OnInstagramClicked;
            mainMenuView.OnFacebookClicked -= OnFacebookClicked;
            mainMenuView.OnTiktokClicked -= OnTiktokClicked;
            mainMenuView.OnDiscordClicked -= OnDiscordClicked;
            mainMenuView.OnYoutubeClicked -= OnYoutubeClicked;
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(MainMenuPresenter));

            // Outbound
            uiService.UIState.OnUIStateChanged += OnUIStateChanged;

            // Inbound
            mainMenuView.OnSteamAuthClicked += OnSteamAuthClicked;
            mainMenuView.OnSignInClicked += OnSignInClicked;
            mainMenuView.OnSignUpClicked += OnSignUpClicked;
            mainMenuView.OnSettingClicked += OnSettingClicked;
            mainMenuView.OnQuitClicked += OnQuitClicked;
            mainMenuView.OnInstagramClicked += OnInstagramClicked;
            mainMenuView.OnFacebookClicked += OnFacebookClicked;
            mainMenuView.OnTiktokClicked += OnTiktokClicked;
            mainMenuView.OnDiscordClicked += OnDiscordClicked;
            mainMenuView.OnYoutubeClicked += OnYoutubeClicked;
        }

        private void OnSteamAuthClicked()
        {
            AsyncHelper.Run(async () =>
            {
                try
                {
                    await gameService.PlayerSteamAuthenticate();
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

        private void OnSignInClicked()
        {
            gameService.PushPhase(GamePhase.SignIn);
        }

        private void OnSignUpClicked()
        {
            gameService.PushPhase(GamePhase.SignUp);
        }

        private void OnSettingClicked()
        {
            gameService.PushPhase(GamePhase.SettingMenu);
        }

        private void OnQuitClicked()
        {
            AsyncHelper.Run(async () =>
            {
                try
                {
                    await gameService.QuitGame();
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

        private void OnInstagramClicked()
        {
            OpenSocialLink(Configuration.INSTAGRAM_URL);
        }

        private void OnFacebookClicked()
        {
            OpenSocialLink(Configuration.FACEBOOK_URL);
        }

        private void OnTiktokClicked()
        {
            OpenSocialLink(Configuration.TIKTOK_URL);
        }

        private void OnDiscordClicked()
        {
            OpenSocialLink(Configuration.DISCORD_URL);
        }

        private void OnYoutubeClicked()
        {
            OpenSocialLink(Configuration.YOUTUBE_URL);
        }

        private static void OpenSocialLink(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return;

            Application.OpenURL(url);
        }

        private void OnUIStateChanged(
            UIState state)
        {
            mainMenuView.SetVisible(state.ShowMainMenu);
        }
        #endregion
    }
}