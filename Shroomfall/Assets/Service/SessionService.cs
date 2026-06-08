using Assets.Network.Interface.Command;
using Assets.Service.Interface;
using Assets.State;
using Assets.State.Interface;
using Contract.DTO.Connection;
using System.Threading.Tasks;

namespace Assets.Service
{
    public class SessionService : IService
    {
        #region Attributes
        private readonly SessionState sessionState;

        private ISessionNetworkCommand sessionNetworkCommand;
        #endregion

        #region Properties
        public bool IsInitialized { get; private set; }
        public ISessionState SessionState { get { return sessionState; } }
        #endregion

        public SessionService()
        {
            sessionState = new SessionState();
        }

        #region Methods
        public void BindNetworkCommand(
            ISessionNetworkCommand command)
        {
            sessionNetworkCommand = command;
        }

        public Task InitializeAsync()
        {
            IsInitialized = true;
            return Task.CompletedTask;
        }

        public Task ShutdownAsync()
        {
            return Task.CompletedTask;
        }

        public async Task<ExistedSessionDTO> FetchSessions()
        {
            return await sessionNetworkCommand.FetchSessions();
        }

        public async Task<SaveGameDTO> LoadSession(
            string playerInstanceId)
        {
            return await sessionNetworkCommand.LoadSession(
                playerInstanceId);
        }

        public async Task CreateSession(
            string playerDefinitionId,
            string roomDefinitionId)
        {
            await sessionNetworkCommand.CreateSession(
                playerDefinitionId,
                roomDefinitionId);
        }
        #endregion
    }
}