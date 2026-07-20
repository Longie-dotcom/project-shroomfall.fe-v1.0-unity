using Assets.Network.Interface.Command;
using Assets.Network.Interface.Receiver;
using Assets.Service;
using Contract.DTO.Feature.Game.Command;
using Contract.DTO.Feature.Game.Response;
using System.Threading.Tasks;

namespace Assets.Network.Handler
{
    public class ConsoleNetworkHandler :
        IConsoleNetworkReceiver,
        IConsoleNetworkCommand
    {
        #region Attributes
        private ConsoleService consoleService;
        private NetworkCommandSender sender = new();
        #endregion

        #region Properties
        public string Group { get; private set; }
        #endregion

        #region Methods
        public void BindService(
            ConsoleService service,
            NetworkService network)
        {
            consoleService = service;
            sender.BindNetwork(network);
        }

        public Task Chat(
            ChatDTO dto)
        {
            //return sender.Send(
            //    NetworkMethod.,
            //    dto
            //);

            return Task.CompletedTask;
        }

        public void OnPlayerChatted(
            MessageChattedDTO dto)
        {
            consoleService.OnPlayerChatted(dto);
        }

        public void OnPlayerEntityChatted(
            MessageChattedDTO dto)
        {
            consoleService.OnPlayerEntityChatted(dto);
        }
        #endregion
    }
}
