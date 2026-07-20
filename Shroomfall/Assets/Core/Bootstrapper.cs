using Assets.LocalStorage;
using Assets.Network;
using Assets.Network.Handler;
using Assets.Service;
using Assets.Utility;
using Steamworks;
using System.Collections;
using UnityEngine;

namespace Assets.Core
{
    public class Bootstrapper : MonoBehaviour
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        #region Methods
        private void Awake()
        {
            GameLogger.Info(Channel.System, $"[{nameof(Bootstrapper)}] Game services are initializing");

            // Make sure coroutine runner exists
            var runner = CoroutineRunner.Instance;

            // Initialize Storage Path
            UserProfileStorage.Initialize();
            DefinitionStorage.Initialize();

            GameLogger.Info(Channel.System, $"[{nameof(Bootstrapper)}] Storage path initialization successfully.");

            // Initialize Steam API
            if (!SteamAPI.Init())
                GameLogger.Info(Channel.System, $"[{nameof(Bootstrapper)}] SteamAPI initialization failed, did you just turn off Steam? ;)");

            GameLogger.Info(Channel.System, $"[{nameof(Bootstrapper)}] SteamAPI initialization successfully.");

            // --- Instantiate services ---
            var authService = new AuthService();
            var consoleService = new ConsoleService();
            var definitionService = new DefinitionService();
            var entityService = new EntityService();
            var gameService = new GameService();
            var playerService = new PlayerService();
            var sessionService = new SessionService();
            var settingService = new SettingService();
            var uiService = new UIService();
            var networkService = new NetworkService();

            GameLogger.Info(Channel.System, $"[{nameof(Bootstrapper)}] Instantiate services successfully");

            // --- Pre-network Auth (HTTP) ---
            var preAuthSession = new AuthNetworkHandler();
            authService.BindNetworkCommand(preAuthSession);

            var preDefinitionSession = new DefinitionNetworkHandler();
            definitionService.BindNetworkCommand(preDefinitionSession);

            GameLogger.Info(Channel.System, $"[{nameof(Bootstrapper)}] Bind http pre-session for Auth Service successfully");

            // --- Register services --- 

            ServiceLocator.Register<AuthService>(authService);
            ServiceLocator.Register<ConsoleService>(consoleService);
            ServiceLocator.Register<DefinitionService>(definitionService);
            ServiceLocator.Register<EntityService>(entityService);
            ServiceLocator.Register<GameService>(gameService);
            ServiceLocator.Register<PlayerService>(playerService);
            ServiceLocator.Register<SessionService>(sessionService);
            ServiceLocator.Register<SettingService>(settingService);
            ServiceLocator.Register<UIService>(uiService);
            ServiceLocator.Register<NetworkService>(networkService);

            GameLogger.Info(Channel.System, $"[{nameof(Bootstrapper)}] Register services to service locator successfully");

            // --- Initialize services ---
            runner.StartCoroutine(
                InitializeServices(
                    authService,
                    consoleService,
                    definitionService,
                    entityService,
                    gameService,
                    playerService,
                    sessionService,
                    settingService,
                    uiService,
                    networkService));
        }
        #endregion

        #region Private Helpers
        private IEnumerator InitializeServices(
            AuthService authService,
            ConsoleService consoleService,
            DefinitionService definitionService,
            EntityService entityService,
            GameService gameService,
            PlayerService playerService,
            SessionService sessionService,
            SettingService settingService,
            UIService uiService,
            NetworkService networkService
            )
        {
            yield return authService.InitializeAsync().AsCoroutine();
            yield return consoleService.InitializeAsync().AsCoroutine();
            yield return definitionService.InitializeAsync().AsCoroutine();
            yield return entityService.InitializeAsync().AsCoroutine();
            yield return gameService.InitializeAsync().AsCoroutine();
            yield return playerService.InitializeAsync().AsCoroutine();
            yield return sessionService.InitializeAsync().AsCoroutine();
            yield return settingService.InitializeAsync().AsCoroutine();
            yield return uiService.InitializeAsync().AsCoroutine();
            yield return networkService.InitializeAsync().AsCoroutine();

            GameLogger.Info(Channel.System, $"[{nameof(Bootstrapper)}] All services initialized successfully");

            // --- Start game ---
            yield return gameService.StartApplication();
        }
        #endregion
    }
}