using Assets.Core;
using Assets.Network;
using Assets.Service.Enum;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Assets.Utility;
using Contract.DTO.Feature.Connection.Response;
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
        private SessionService sessionService;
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
        public Task InitializeAsync()
        {
            // Resolve dependecies
            uiService = ServiceLocator.Get<UIService>();
            playerService = ServiceLocator.Get<PlayerService>();
            sessionService = ServiceLocator.Get<SessionService>();
            authService = ServiceLocator.Get<AuthService>();
            networkService = ServiceLocator.Get<NetworkService>();
            entityService = ServiceLocator.Get<EntityService>();
            definitionService = ServiceLocator.Get<DefinitionService>();

            GameState.OnChangedPhase += uiService.ApplyGameState;
            networkService.OnDisconnected += OnDisconnected;

            IsInitialized = true;
            return Task.CompletedTask;
        }

        public Task ShutdownAsync()
        {
            GameState.OnChangedPhase -= uiService.ApplyGameState;
            networkService.OnDisconnected -= OnDisconnected;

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
            GameLogger.Warning(Channel.Service, $"[{nameof(GameService)}] Redirect to main menu");
            BackToMenu();
        }

        public async Task QuitGame()
        {
            GameLogger.Warning(Channel.Service, $"[{nameof(GameService)}] Quitting game via UI menu...");
            await ServiceLocator.ShutdownAll();

            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                UnityEngine.Application.Quit(); 
            #endif
        }

        public void BackToMenu()
        {
            gameState.RequestNewScene(GamePhase.MainMenu);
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
            });
        }

        public async Task PlayerSignUp(
            string email,
            string password,
            string name)
        {
            await ExecuteAuthPipeline(async () =>
            {
                await authService.Register(email, password, name);
            });
        }

        public async Task PlayerSteamAuthenticate()
        {
            await ExecuteAuthPipeline(async () =>
            {
                await authService.SteamAuth();
            });
        }

        public async Task PlayerLogout()
        {
            await HandleInvalidateSession();
        }

        public async Task LoadSessionAndWorld(
            string sessionId)
        {
            var session = await sessionService.LoadSession(sessionId);
            LoadSaveGame(session);

            PushPhase(GamePhase.InGame);
        }

        public async Task BackHome()
        {
            var room = await playerService.BackHomeAsync();
            LoadSaveGame(room);
        }

        public async Task EnterHub(
            string hubRoomSpatialId)
        {
            var room = await playerService.EnterHubAsync(hubRoomSpatialId);
            LoadSaveGame(room);
        }

        public async Task EnterCombat(
            string combatRunDefinitionId)
        {
            var run = await playerService.EnterCombatAsync(combatRunDefinitionId);
            LoadSaveGame(run.SaveGame);
        }
        #endregion

        private async Task ExecuteAuthPipeline(
            Func<Task> flow)
        {
            try
            {
                await flow();
                await HandleConnectionEstablish(authService.AuthState.Token);
            }
            finally
            {
                PopPhase();
            }

            gameState.RequestNewScene(GamePhase.ListSession);
        }

        private void OnDisconnected(
            DisconnectReason reason)
        {
            switch (reason)
            {
                case DisconnectReason.Expected:
                    // Ignore.
                    return;

                case DisconnectReason.ConnectionLost:
                    AsyncHelper.Run(uiService, TryReconnect);
                    break;

                case DisconnectReason.ServerShutdown:
                    AsyncHelper.Run(uiService, async () =>
                    {
                        await HandleInvalidateSession();
                    });
                    break;
            }
        }

        private async Task HandleConnectionEstablish(
            string token)
        {
            await networkService.ConnectAsync(token);
            await definitionService.RefreshDefinitions();
        }

        private async Task HandleInvalidateSession(
            bool goToMainMenu = true)
        {
            try
            {
                await networkService.ShutdownAsync();
                playerService.UnloadPlayerData();
                entityService.UnloadEntitiesData();
            }
            finally
            {
                PopPhase();
            }

            if (goToMainMenu)
                BackToMenu();
        }

        private async Task TryReconnect()
        {
            // Try refreshing the access token
            var success = await authService.Refresh();

            if (!success)
            {
                GameLogger.Warning(
                    Channel.Service,
                    $"[{nameof(GameService)}] Refresh token failed. Invalidating session.");

                await HandleInvalidateSession();
                return;
            }

            GameLogger.Info(
                Channel.Service,
                $"[{nameof(GameService)}] Refresh succeeded. Reconnecting...");

            await HandleConnectionEstablish(authService.AuthState.Token);
        }

        private void LoadSaveGame(
            SaveGameDTO saveGame)
        {
            playerService.LoadPlayerData(saveGame.PlayerData);

            saveGame.RoomData.Entities.Add(saveGame.PlayerData);

            entityService.UnloadEntitiesData();
            entityService.LoadEntitiesData(saveGame.RoomData.Entities);

            gameState.LoadWorld(saveGame.RoomData.Room.DefinitionID);
        }
        #endregion
    }
}
