using Assets.Core;
using Assets.Network;
using Assets.Service.Enum;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using System.Threading.Tasks;

namespace Assets.Service
{
    public class GameService : IService
    {
        #region Attributes
        private readonly GameState gameState;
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
            var playerService = ServiceLocator.Get<PlayerService>();
            playerService.PlayerState.OnPlayerDataReady += PlayerReady;

            var uiService = ServiceLocator.Get<UIService>();
            GameState.OnChangedPhase += uiService.ApplyGameState;

            IsInitialized = true;
            return Task.CompletedTask;
        }

        public Task ShutdownAsync()
        {
            var playerService = ServiceLocator.Get<PlayerService>();
            playerService.PlayerState.OnPlayerDataReady -= PlayerReady;

            var uiService = ServiceLocator.Get<UIService>();
            GameState.OnChangedPhase -= uiService.ApplyGameState;

            return Task.CompletedTask;
        }

        public void NotifySceneReady()
        {
            gameState.NotifySceneReady();
        }

        public void PushPhase(
            GamePhase overlay)
        {
            gameState.PushPhase(overlay);
        }

        public void PopPhase()
        {
            gameState.PopPhase();
        }

        #region App Life-cycle
        public void StartGame()
        {
            gameState.RequestNewScene(GamePhase.Menu);
        }
        #endregion

        #region Player Life-cycle
        public async Task PlayerSignIn(
            string email, 
            string password)
        {
            var authService = ServiceLocator.Get<AuthService>();

            // Authenticate player and save token
            await authService.Login(email, password);

            // Establish session
            await HandleSessionEstablish(authService.AuthState.Token);
        }

        public async Task PlayerSignUp(
            string email,
            string password,
            string name,
            string preferredLocale)
        {
            var authService = ServiceLocator.Get<AuthService>();

            // Create new player account and save token
            await authService.Register(email, password, name, preferredLocale);

            // Establish session
            await HandleSessionEstablish(authService.AuthState.Token);
        }

        public void PlayerReady()
        {
            gameState.RequestNewScene(GamePhase.InGame);
        }

        public async Task PlayerLogout()
        {
            var networkService = ServiceLocator.Get<NetworkService>();
            var playerService = ServiceLocator.Get<PlayerService>();
            var entityService = ServiceLocator.Get<EntityService>();

            // Disconnect network
            await networkService.ShutdownAsync();

            // Unload data
            playerService.UnloadPlayerData();
            entityService.UnloadEntitiesData();

            gameState.RequestNewScene(GamePhase.Menu);
        }

        private async Task HandleSessionEstablish(
            string token)
        {
            var networkService = ServiceLocator.Get<NetworkService>();
            var playerService = ServiceLocator.Get<PlayerService>();

            // Connect to the game service and start session
            await networkService.ConnectAsync(token);
            await networkService.Session.StartSessionAsync();

            // Request existed session
        }
        #endregion
        #endregion
    }
}
