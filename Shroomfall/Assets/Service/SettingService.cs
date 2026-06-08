using Assets.LocalStorage;
using Assets.Network.Interface.Command;
using Assets.Service.Enum;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Contract;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Service
{
    public class SettingService : IService
    {
        #region Attributes
        private readonly SettingState settingState;

        private ISettingNetworkCommand settingNetworkCommand;
        #endregion

        #region Properties
        public bool IsInitialized { get; private set; } = false;
        public ISettingState SettingState { get { return settingState; } }
        #endregion

        public SettingService()
        {
            settingState = new SettingState();
            SetScreenPreset(ScreenPreset.Full);

            var profile = UserProfileStorage.Load();

            // Set the locale
            if (profile != null && !string.IsNullOrEmpty(profile.PreferredLocale))
            {
                settingState.SetCurrentLocale(profile.PreferredLocale);
            }
            else
            {
                settingState.SetCurrentLocale(Constraint.DEFAULT_LOCALE);
            }
        }

        #region Methods
        public void BindNetworkCommand(
            ISettingNetworkCommand command)
        {
            settingNetworkCommand = command;
        }

        public Task InitializeAsync()
        {
            IsInitialized = true;
            return Task.CompletedTask;
        }

        public Task ShutdownAsync()
        {
            return Task.CompletedTask;
        }

        public void SetScreenPreset(
            ScreenPreset screenPreset)
        {
            settingState.SetScreenPreset(screenPreset);

            // Apply resolution
            Screen.SetResolution(
                SettingState.ScreenWidth,
                SettingState.ScreenHeight,
                SettingState.Fullscreen
            );

            // Update UI reference resolution
            Canvas.ForceUpdateCanvases();
        }

        public async Task ChangeLocale(
            string locale)
        {
            // Save to storage first
            UserProfileStorage.Save(new UserProfileDTO
            {
                PreferredLocale = locale
            });

            // Change runtime
            settingState.SetCurrentLocale(locale);

            // Update preferred on server
            await settingNetworkCommand.UpdatePreferredLocale(locale);
        }

        public string GetCurrentLocale()
        {
            return settingState.CurrentLocale;
        }
        #endregion
    }
}
