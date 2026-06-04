using Assets.Network;
using Assets.Network.Handler;
using Assets.Service;
using Assets.Utility;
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
            GameLogger.Info(
                Channel.System, 
                "Game services are initializing");

            // Make sure coroutine runner exists
            var runner = CoroutineRunner.Instance;

            // --- Instantiate services ---
            var authService = new AuthService();
            var consoleService = new ConsoleService();
            var entityService = new EntityService();
            var gameService = new GameService();
            var playerService = new PlayerService();
            var settingService = new SettingService();
            var uiService = new UIService();
            var networkService = new NetworkService();

            GameLogger.Info(
                Channel.System,
                "Instantiate services successfully");

            // --- Pre-session Auth (HTTP) ---
            var preAuthSession = new AuthNetworkHandler();
            authService.BindNetworkCommand(preAuthSession);

            GameLogger.Info(
                Channel.System,
                "Bind http pre-session for Auth Service successfully");

            // --- Register services --- 

            ServiceLocator.Register<AuthService>(authService);
            ServiceLocator.Register<ConsoleService>(consoleService);
            ServiceLocator.Register<EntityService>(entityService);
            ServiceLocator.Register<GameService>(gameService);
            ServiceLocator.Register<PlayerService>(playerService);
            ServiceLocator.Register<SettingService>(settingService);
            ServiceLocator.Register<UIService>(uiService);
            ServiceLocator.Register<NetworkService>(networkService);

            GameLogger.Info(
                Channel.System,
                "Register services to service locator successfully");

            // --- Initialize services ---
            runner.StartCoroutine(
                InitializeServices(
                    authService,
                    consoleService,
                    entityService,
                    gameService,
                    playerService,
                    settingService,
                    uiService,
                    networkService));
        }
        #endregion

        #region Private Helpers
        private IEnumerator InitializeServices(
            AuthService authService,
            ConsoleService consoleService,
            EntityService entityService,
            GameService gameService,
            PlayerService playerService,
            SettingService settingService,
            UIService uiService,
            NetworkService networkService
            )
        {
            yield return authService.InitializeAsync().AsCoroutine();
            yield return consoleService.InitializeAsync().AsCoroutine();
            yield return entityService.InitializeAsync().AsCoroutine();
            yield return gameService.InitializeAsync().AsCoroutine();
            yield return playerService.InitializeAsync().AsCoroutine();
            yield return settingService.InitializeAsync().AsCoroutine();
            yield return uiService.InitializeAsync().AsCoroutine();
            yield return networkService.InitializeAsync().AsCoroutine();

            GameLogger.Info(
                Channel.System, 
                "All services initialized successfully");

            // --- Start game ---
            gameService.StartGame();
        }
        #endregion
    }
}