using Assets.Core;
using Assets.Network.Handler;
using Assets.Network.Interface.Receiver;
using Assets.Service;
using Assets.Utility;
using System.Threading.Tasks;

namespace Assets.Network
{
    public sealed class NetworkSessionCoordinator
    {
        #region Attributes
        private readonly NetworkService network;

        private AuthNetworkHandler auth;
        private ConsoleNetworkHandler console;
        private EntityNetworkHandler entity;
        private PlayerNetworkHandler player;
        #endregion

        #region Properties
        #endregion

        public NetworkSessionCoordinator(
            NetworkService network)
        {
            this.network = network;
        }

        #region Methods
        public async Task StartSessionAsync()
        {
            // Get services (app-scoped)
            var authService = ServiceLocator.Get<AuthService>();
            var consoleService = ServiceLocator.Get<ConsoleService>();
            var entityService = ServiceLocator.Get<EntityService>();
            var playerService = ServiceLocator.Get<PlayerService>();

            // --- Instantiate handlers (session-scoped) ---
            auth = new AuthNetworkHandler();
            console = new ConsoleNetworkHandler();
            entity = new EntityNetworkHandler();
            player = new PlayerNetworkHandler();

            // --- Bind services to handlers to network ---
            authService.BindNetworkCommand(auth);
            auth.BindService(authService, network);

            consoleService.BindNetworkCommand(console);
            console.BindService(consoleService, network);

            entityService.BindNetworkCommand(entity);
            entity.BindService(entityService, network);

            playerService.BindNetworkCommand(player);
            player.BindService(playerService, network);

            // --- Register receivers ---
            network.Register<IAuthNetworkReceiver>(auth);
            network.Register<IConsoleNetworkReceiver>(console);
            network.Register<IEntityNetworkReceiver>(entity);
            network.Register<IPlayerNetworkReceiver>(player);

            // --- Ensure everything is ready ---
            await network.WaitUntilReady();

            GameLogger.Info(
                Channel.System, 
                "Network session started successfully");
        }

        public Task EndSessionAsync()
        {
            // --- Unregister all handlers ---
            network.Unregister<IAuthNetworkReceiver>();
            network.Unregister<IConsoleNetworkReceiver>();
            network.Unregister<IEntityNetworkReceiver>();
            network.Unregister<IPlayerNetworkReceiver>();

            // --- Clear all handlers ---
            auth = null;
            console = null;
            entity = null;
            player = null;

            GameLogger.Info(
                Channel.System, 
                "Network session ended");

            // --- Pre-session Auth (HTTP) ---
            var authService = ServiceLocator.Get<AuthService>();
            var preAuthSession = new AuthNetworkHandler();
            authService.BindNetworkCommand(preAuthSession);

            GameLogger.Info(
                Channel.System, 
                "Re-bind http pre-session for Auth Service successfully");

            return Task.CompletedTask;
        }
        #endregion
    }
}
