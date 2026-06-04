using Assets.Network.Interface.Command;
using Assets.Network.Interface.Receiver;
using Assets.Service;
using Assets.Utility;
using Contract;
using Contract.DTO.Connection;
using Contract.DTO.Game;
using System.Threading.Tasks;

namespace Assets.Network.Handler
{
    public class PlayerNetworkHandler :
        IPlayerNetworkReceiver,
        IPlayerNetworkCommand
    {
        #region Attributes
        private PlayerService playerService;
        private NetworkCommandSender sender = new();
        #endregion

        #region Properties
        public string Group { get; private set; }
        #endregion

        public PlayerNetworkHandler() { }

        #region Methods
        public void BindService(PlayerService service, NetworkService network)
        {
            playerService = service;
            sender.BindNetwork(network);
        }

        public Task Move(
            MoveDTO dto)
        {
            return sender.Send(
                NetworkMethod.Move, dto);
        }

        public Task UpdateAppearance(
            UpdatePlayerAppearanceDTO dto)
        {
            return HttpCaller.PutAsync<UpdatePlayerAppearanceDTO, VoidResponse>(
                $"{Configuration.GAME_CONTROLLER}appearance",
                dto
            );
        }

        public Task<RoomSnapshotDTO> TouchEntity(
            string entityInstanceId)
        {
            return HttpCaller.PostAsync<object, RoomSnapshotDTO>(
                $"{Configuration.GAME_CONTROLLER}topology/entity/{entityInstanceId}/travel",
                new { }
            );
        }
        #endregion
    }
}
