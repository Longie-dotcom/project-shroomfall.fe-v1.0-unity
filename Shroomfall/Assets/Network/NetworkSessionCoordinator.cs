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
        private readonly NetworkService networkService;

        private AuthNetworkHandler auth;
        private ConsoleNetworkHandler console;
        private DefinitionNetworkHandler definition;
        private EntityNetworkHandler entity;
        private PlayerNetworkHandler player;
        private SessionNetworkHandler session;
        private SettingNetworkHandler setting;
        #endregion

        #region Properties
        #endregion

        public NetworkSessionCoordinator(
            NetworkService network)
        {
            networkService = network;
        }

        #region Methods
        public async Task StartSessionAsync()
        {
            // Get services (app-scoped)
            var authService = ServiceLocator.Get<AuthService>();
            var consoleService = ServiceLocator.Get<ConsoleService>();
            var definitionService = ServiceLocator.Get<DefinitionService>();
            var entityService = ServiceLocator.Get<EntityService>();
            var playerService = ServiceLocator.Get<PlayerService>();
            var sessionService = ServiceLocator.Get<SessionService>();
            var settingService = ServiceLocator.Get<SettingService>();

            // --- Instantiate handlers (session-scoped) ---
            auth = new AuthNetworkHandler();
            console = new ConsoleNetworkHandler();
            definition = new DefinitionNetworkHandler();
            entity = new EntityNetworkHandler();
            player = new PlayerNetworkHandler();
            session = new SessionNetworkHandler();
            setting = new SettingNetworkHandler();

            // --- Bind services to handlers to network ---
            authService.BindNetworkCommand(auth);
            auth.BindService(authService, networkService);

            consoleService.BindNetworkCommand(console);
            console.BindService(consoleService, networkService);

            definitionService.BindNetworkCommand(definition);
            definition.BindService(definitionService, networkService);

            entityService.BindNetworkCommand(entity);
            entity.BindService(entityService, networkService);

            playerService.BindNetworkCommand(player);
            player.BindService(playerService, networkService);
            
            sessionService.BindNetworkCommand(session);
            session.BindService(sessionService, networkService);

            settingService.BindNetworkCommand(setting);
            setting.BindService(settingService, networkService);

            // --- Register receivers ---
            networkService.Register<IAuthNetworkReceiver>(auth);
            networkService.Register<IConsoleNetworkReceiver>(console);
            networkService.Register<IDefinitionNetworkReceiver>(definition);
            networkService.Register<IEntityNetworkReceiver>(entity);
            networkService.Register<IPlayerNetworkReceiver>(player);
            networkService.Register<ISessionNetworkReceiver>(session);
            networkService.Register<ISettingNetworkReceiver>(setting);

            // --- Ensure everything is ready ---
            await networkService.WaitUntilReady();

            GameLogger.Info(Channel.System, $"[{nameof(NetworkSessionCoordinator)}] Network session started successfully");
        }

        public Task EndSessionAsync()
        {
            // --- Unregister all handlers ---
            networkService.Unregister<IAuthNetworkReceiver>();
            networkService.Unregister<IConsoleNetworkReceiver>();
            networkService.Unregister<IDefinitionNetworkReceiver>();
            networkService.Unregister<IEntityNetworkReceiver>();
            networkService.Unregister<IPlayerNetworkReceiver>();
            networkService.Unregister<ISessionNetworkReceiver>();
            networkService.Unregister<ISettingNetworkReceiver>();

            // --- Clear all handlers ---
            auth = null;
            console = null;
            definition = null;
            entity = null;
            player = null;
            session = null;
            setting = null;

            GameLogger.Info(Channel.System, $"[{nameof(NetworkSessionCoordinator)}] Network session ended");

            // --- Pre-network Auth and Definition (HTTP) ---
            var authService = ServiceLocator.Get<AuthService>();
            var preAuthSession = new AuthNetworkHandler();
            authService.BindNetworkCommand(preAuthSession);

            var definitionService = ServiceLocator.Get<DefinitionService>();
            var preDefinitionSession = new DefinitionNetworkHandler();
            definitionService.BindNetworkCommand(preDefinitionSession);

            GameLogger.Info(Channel.System, $"[{nameof(NetworkSessionCoordinator)}] Re-bind http pre-session for Auth Service successfully");

            return Task.CompletedTask;
        }
        #endregion
    }
}
