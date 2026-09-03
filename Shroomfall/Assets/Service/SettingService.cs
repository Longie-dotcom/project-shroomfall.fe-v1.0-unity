using Assets.Core;
using Assets.LocalStorage;
using Assets.Network.Interface.Command;
using Assets.Service.Enum;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Contract;
using System.Threading.Tasks;

namespace Assets.Service
{
    public class SettingService : IService
    {
        #region Attributes
        private readonly SettingState settingState;

        private DefinitionService definitionService;
        private ISettingNetworkCommand settingNetworkCommand;
        #endregion

        #region Properties
        public bool IsInitialized { get; private set; } = false;
        public ISettingState SettingState { get { return settingState; } }
        #endregion

        public SettingService()
        {
            settingState = new SettingState();

            var profile = UserProfileStorage.Load();

            // Locale
            if (profile != null && !string.IsNullOrEmpty(profile.PreferredLocale))
            {
                settingState.SetCurrentLocale(profile.PreferredLocale);
            }
            else
            {
                settingState.SetCurrentLocale(Constraint.DEFAULT_LOCALE);
            }

            // Screen preset
            if (profile != null && !string.IsNullOrEmpty(profile.ScreenPresent) && System.Enum.TryParse<ScreenPreset>(profile.ScreenPresent, ignoreCase: true, out var screenPreset))
            {
                settingState.SetScreenPreset(screenPreset);
            }
            else
            {
                settingState.SetScreenPreset(ScreenPreset.Full);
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
            // Resolve setting service
            definitionService = ServiceLocator.Get<DefinitionService>();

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
            SaveToStorage();

        }

        public void ChangeLocale(
            string locale)
        {
            settingState.SetCurrentLocale(locale);
            SaveToStorage();

            // Clear locale cache
            definitionService.ClearLocaleCache();
        }

        public string GetCurrentLocale()
        {
            return settingState.CurrentLocale;
        }

        private void SaveToStorage()
        {
            UserProfileStorage.Save(new UserProfileDTO
            {
                PreferredLocale = settingState.CurrentLocale,
                ScreenPresent = settingState.ScreenPreset.ToString(),
            });
        }
        #endregion
    }
}
