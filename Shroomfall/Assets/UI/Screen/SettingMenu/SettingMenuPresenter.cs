using Assets.Service;
using Assets.Service.Enum;
using Assets.State;
using System;

namespace Assets.UI.Screen.SettingMenu
{
    public class SettingMenuPresenter
    {
        #region Attributes
        private readonly GameService gameService;
        private readonly UIService uiService;
        private readonly SettingService settingService;
        private readonly SettingMenuView settingMenuView;

        private bool disposed;
        #endregion

        #region Properties
        #endregion

        public SettingMenuPresenter(
            GameService gameService,
            UIService uiService,
            SettingService settingService,
            SettingMenuView settingMenuView)
        {
            this.gameService = gameService;
            this.uiService = uiService;
            this.settingService = settingService;
            this.settingMenuView = settingMenuView;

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
            settingMenuView.OnBackClicked -= OnBackClicked;
            settingMenuView.OnSmallScreenClicked -= OnSmallScreenClicked;
            settingMenuView.OnMediumScreenClicked -= OnMediumScreenClicked;
            settingMenuView.OnFullScreenClicked -= OnFullScreenClicked;
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(SettingMenuPresenter));

            // Outbound
            uiService.UIState.OnUIStateChanged += OnUIStateChanged;

            // Inbound
            settingMenuView.OnBackClicked += OnBackClicked;
            settingMenuView.OnSmallScreenClicked += OnSmallScreenClicked;
            settingMenuView.OnMediumScreenClicked += OnMediumScreenClicked;
            settingMenuView.OnFullScreenClicked += OnFullScreenClicked;
        }

        private void OnSmallScreenClicked()
        {
            settingService.SetScreenPreset(ScreenPreset.Small);
        }

        private void OnMediumScreenClicked()
        {
            settingService.SetScreenPreset(ScreenPreset.Medium);
        }

        private void OnFullScreenClicked()
        {
            settingService.SetScreenPreset(ScreenPreset.Full);
        }

        private void OnUIStateChanged(
            UIState state)
        {
            settingMenuView.SetVisible(state.ShowSettingMenu);
        }

        private void OnBackClicked()
        {
            gameService.PopPhase();
        }
        #endregion
    }
}