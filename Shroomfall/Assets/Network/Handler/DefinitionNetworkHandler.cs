using Assets.Network.Interface.Command;
using Assets.Network.Interface.Receiver;
using Assets.Service;
using Assets.Utility;
using Contract.DTO.Design;
using System.Threading.Tasks;

namespace Assets.Network.Handler
{
    public class DefinitionNetworkHandler :
        IDefinitionNetworkReceiver,
        IDefinitionNetworkCommand
    {
        #region Attributes
        private DefinitionService definitionService;
        private NetworkCommandSender sender = new();
        #endregion

        #region Properties
        public string Group { get; private set; }
        #endregion

        #region Methods
        public void BindService(
            DefinitionService service,
            NetworkService network)
        {
            definitionService = service;
            sender.BindNetwork(network);
        }

        #nullable enable
        public async Task<DefinitionSnapshotDTO?> Refresh(
            long version)
        {
            return await HttpCaller.GetAsync<DefinitionSnapshotDTO?>(
                $"{Configuration.DESIGN_CONTROLLER}{version}"
            );
        }

        public async Task<ExistLocalesDTO> FetchLocales()
        {
            return await HttpCaller.GetAsync<ExistLocalesDTO>(
                $"{Configuration.DESIGN_CONTROLLER}"
            );
        }
        #endregion
    }
}
