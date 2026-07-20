using Assets.Core;
using Assets.Network.Interface.Command;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Contract.DTO.Feature.Game.Command;
using Contract.DTO.Feature.Game.Response;
using System.Threading.Tasks;

namespace Assets.Service
{
    public class ConsoleService : IService
    {
        #region Attributes
        private readonly ConsoleState consoleState;
        
        public IConsoleNetworkCommand consoleNetworkCommand;
        #endregion

        #region Properties
        public bool IsInitialized { get; private set; } = false;
        public IConsoleState ConsoleState { get { return consoleState; } }
        #endregion

        public ConsoleService()
        {
            consoleState = new ConsoleState();
        }

        #region Methods
        public Task InitializeAsync()
        {
            IsInitialized = true;
            return Task.CompletedTask;
        }

        public Task ShutdownAsync()
        {
            return Task.CompletedTask;
        }

        public void BindNetworkCommand(
            IConsoleNetworkCommand command)
        {
            consoleNetworkCommand = command;
        }

        #region Senders
        public async Task PlayerChat(
            string message)
        {
            if (!ServiceLocator.Get<PlayerService>().PlayerState.HasJoined)
                return;

            var dto = new ChatDTO()
            {
                //Content = message
            };
            await consoleNetworkCommand.Chat(dto);
        }
        #endregion

        #region Receivers
        public void OnPlayerChatted(
            MessageChattedDTO dto)
        {
            CoroutineRunner.Instance.Schedule(() =>
            {
                //consoleState.OnPlayerChatted(
                //    dto.UserName,
                //    dto.Content);
            });
        }

        public void OnPlayerEntityChatted(
            MessageChattedDTO dto)
        {
            CoroutineRunner.Instance.Schedule(() =>
            {
                //consoleState.OnPlayerEntityChatted(
                //    dto.UserName,
                //    dto.Content);
            });
        }
        #endregion
        #endregion
    }
}
