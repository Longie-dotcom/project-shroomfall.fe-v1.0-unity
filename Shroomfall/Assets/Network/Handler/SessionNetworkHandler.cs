using Assets.Network.Interface.Command;
using Assets.Network.Interface.Receiver;
using Assets.Service;
using Assets.Utility;
using Contract.DTO.Connection;
using System.Threading.Tasks;

namespace Assets.Network.Handler
{
    public class SessionNetworkHandler :
        ISessionNetworkReceiver,
        ISessionNetworkCommand
    {
        #region Attributes
        private SessionService sessionService;
        private NetworkCommandSender sender = new();
        #endregion

        #region Properties
        public string Group { get; private set; }
        #endregion

        #region Methods
        public void BindService(
            SessionService service,
            NetworkService network)
        {
            sessionService = service;
            sender.BindNetwork(network);
        }

        public async Task<ExistedSessionDTO> FetchSessions()
        {
            return await HttpCaller.GetAsync<ExistedSessionDTO>(
                $"{Configuration.CONNECT_CONTROLLER}sessions"
            );
        }

        public async Task<ExistedSessionEntryDTO> CreateSession(
            string playerDefinitionId,
            string roomDefinitionId)
        {
            var dto = new CreateSessionDTO
            {
                PlayerDefinitionID = playerDefinitionId,
                RoomDefinitionID = roomDefinitionId
            };

            return await HttpCaller.PostAsync<CreateSessionDTO, ExistedSessionEntryDTO>(
                $"{Configuration.CONNECT_CONTROLLER}session",
                dto
            );
        }

        public async Task<SaveGameDTO> LoadSession(
            string playerInstanceId)
        {
            var dto = new LoadSessionDTO
            {
                PlayerInstanceID = playerInstanceId
            };

            return await HttpCaller.PostAsync<LoadSessionDTO, SaveGameDTO>(
                $"{Configuration.CONNECT_CONTROLLER}session/load",
                dto
            );
        }
        #endregion
    }
}