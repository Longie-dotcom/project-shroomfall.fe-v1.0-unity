using Assets.Core;
using Assets.LocalStorage;
using Assets.Network.Interface.Command;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Assets.Utility;
using Contract.DTO.Definition.MetaDomain;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Assets.Service
{
    public class DefinitionService : IService
    {
        #region Attributes
        private readonly DefinitionState definitionState;
        
        public IDefinitionNetworkCommand definitionNetworkCommand;
        private SettingService settingService;
        private Dictionary<string, string> localeCache = new();
        #endregion

        #region Properties
        public bool IsInitialized { get; private set; }
        public IDefinitionState DefinitionState { get { return definitionState; } }
        #endregion

        public DefinitionService()
        {
            definitionState = new DefinitionState();
        }

        #region Methods
        public Task InitializeAsync()
        {
            // Resolve setting service
            settingService = ServiceLocator.Get<SettingService>();

            // Reload current definition from local file
            var cached = DefinitionStorage.Load();

            // Load definition on state
            if (cached != null)
                definitionState.SetSnapshot(cached);

            IsInitialized = true;
            return Task.CompletedTask;
        }

        public Task ShutdownAsync()
        {
            return Task.CompletedTask;
        }

        public void BindNetworkCommand(
            IDefinitionNetworkCommand command)
        {
            definitionNetworkCommand = command;
        }

        public string GetLocalizedText(
            string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return string.Empty;

            // fast path (cached)
            if (localeCache.TryGetValue(key, out var cached))
                return cached;

            var locale = DefinitionState.Snapshot.Locales
                .FirstOrDefault(x => x.Code == settingService.GetCurrentLocale());

            if (locale == null || locale.LocalizationEntries == null)
                return key;

            var entry = locale.LocalizationEntries
                .FirstOrDefault(e => e.Key == key);

            if (entry != null)
            {
                localeCache[key] = entry.Value;
                return entry.Value;
            }

            return key;
        }

        public void ClearLocaleCache()
        {
            localeCache.Clear();
        }

        public List<ItemDefinitionDTO> GetItemDefinitions()
        {
            return DefinitionState.Snapshot.Items;
        }
        #region Senders
        public async Task RefreshDefinitions()
        {
            var result = await definitionNetworkCommand.Refresh(definitionState.Version);

            // Already latest version
            if (result == null)
            {
                GameLogger.Warning(Channel.Service, $"[{nameof(DefinitionService)}] No new definition updated.");
                return;
            }

            // Pernamently save to local file
            DefinitionStorage.Save(result);

            // Load on state
            definitionState.SetSnapshot(result);
        }
        #endregion

        #region Receivers
        #endregion
        #endregion
    }
}
