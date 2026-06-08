using Assets.Core;
using Assets.LocalStorage;
using Assets.Network;
using Assets.Service.Enum;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Assets.Utility;
using System;
using System.Threading.Tasks;

namespace Assets.Service
{
    public class GameService : IService
    {
        #region Attributes
        private readonly GameState gameState;

        private UIService uiService;
        private PlayerService playerService;
        private AuthService authService;
        private NetworkService networkService;
        private EntityService entityService;
        private DefinitionService definitionService;
        #endregion

        #region Properties
        public bool IsInitialized { get; private set; } = false;
        public IGameState GameState { get { return gameState; } }
        #endregion

        public GameService()
        {
            gameState = new GameState();
        }

        #region Methods
        public async Task InitializeAsync()
        {
            // Resolve dependecies
            uiService = ServiceLocator.Get<UIService>();
            playerService = ServiceLocator.Get<PlayerService>();
            authService = ServiceLocator.Get<AuthService>();
            networkService = ServiceLocator.Get<NetworkService>();
            entityService = ServiceLocator.Get<EntityService>();
            definitionService = ServiceLocator.Get<DefinitionService>();

            GameState.OnChangedPhase += uiService.ApplyGameState;
            networkService.OnDisconnected += async () =>
            {
                var cached = SecureStorage.Load();

                if (cached == null || string.IsNullOrWhiteSpace(cached.RefreshToken))
                {
                    GameLogger.Warning(Channel.Service, "Network was disconnected, no token found in storage, session invalidating executed");
                    await InvalidateSession();
                    return;
                }

                // Pass the full 'cached' variable here as well
                var success = await authService.Refresh(cached);
                if (!success)
                {
                    GameLogger.Warning(Channel.Service, "Network was disconnected, token refreshing was failed, session invalidating executed");
                    await InvalidateSession();
                    return;
                }

                // Re-establish
                GameLogger.Warning(Channel.Service, "Network was disconnected, token refreshing was success, retry reconnecting");
                await HandleConnectionEstablish(authService.AuthState.Token);
            };

            IsInitialized = true;
        }

        public Task ShutdownAsync()
        {
            var uiService = ServiceLocator.Get<UIService>();
            GameState.OnChangedPhase -= uiService.ApplyGameState;

            return Task.CompletedTask;
        }

        public void NotifySceneReady()
        {
            gameState.NotifySceneReady();
        }

        public void PushPhase(
            GamePhase gamePhase)
        {
            gameState.PushPhase(gamePhase);
        }

        public void PopPhase()
        {
            gameState.PopPhase();
        }

        #region App Life-cycle
        public async Task StartApplication()
        {
            var cached = SecureStorage.Load();

            if (cached == null || string.IsNullOrWhiteSpace(cached.AccessToken))
            {
                GameLogger.Warning(Channel.Service, "No token found in storage, redirect to main menu");
                gameState.RequestNewScene(GamePhase.MainMenu);
                return;
            }

            // Pass the entire cache object so the handler can read both tokens
            var success = await authService.Refresh(cached);
            if (!success)
            {
                GameLogger.Warning(Channel.Service, "Token refreshing was failed, session invalidating executed");
                await InvalidateSession();
                return;
            }

            await ExecuteAuthPipeline(async () =>
            {
                await HandleConnectionEstablish(authService.AuthState.Token);
            });
        }

        public async Task QuitGame()
        {
            GameLogger.Warning(Channel.Service, "Quitting game...");

            await ServiceLocator.ShutdownAll();

            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }
        #endregion

        #region Player Life-cycle
        public async Task PlayerSignIn(
            string email,
            string password)
        {
            await ExecuteAuthPipeline(async () =>
            {
                await authService.Login(email, password);

                await HandleConnectionEstablish(authService.AuthState.Token);
            });
        }

        public async Task PlayerSignUp(
            string email,
            string password,
            string name,
            string preferredLocale)
        {
            await ExecuteAuthPipeline(async () =>
            {
                await authService.Register(email, password, name, preferredLocale);

                await HandleConnectionEstablish(authService.AuthState.Token);
            });
        }

        public async Task PlayerSteamAuthenticate()
        {
            await ExecuteAuthPipeline(async () =>
            {
                await authService.SteamAuth();

                await HandleConnectionEstablish(authService.AuthState.Token);
            });
        }

        public async Task PlayerLogout()
        {
            await InvalidateSession();
        }
        #endregion

        private async Task HandleConnectionEstablish(
            string token)
        {
            await networkService.ConnectAsync(token);
            await networkService.Session.StartSessionAsync();

            await definitionService.RefreshDefinitions();
        }

        private async Task ExecuteAuthPipeline(
            Func<Task> flow)
        {
            PushPhase(GamePhase.Loading);

            try
            {
                await flow();
            }
            finally
            {
                PopPhase();
            }

            gameState.RequestNewScene(GamePhase.InGame);
        }

        private async Task InvalidateSession(
            bool goToMainMenu = true)
        {
            PushPhase(GamePhase.Loading);

            try
            {
                await networkService.ShutdownAsync();

                SecureStorage.Clear();

                playerService.UnloadPlayerData();
                entityService.UnloadEntitiesData();
            }
            finally
            {
                PopPhase();
            }

            if (goToMainMenu)
                gameState.RequestNewScene(GamePhase.MainMenu);
        }
        #endregion
    }
}
