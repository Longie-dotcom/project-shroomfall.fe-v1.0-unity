using Assets.Network.Interface.Command;
using Assets.Network.Interface.Receiver;
using Assets.Service;
using Contract.DTO.Game;
using Contract.DTO.Runtime;

namespace Assets.Network.Handler
{
    public class EntityNetworkHandler :
        IEntityNetworkReceiver,
        IEntityNetworkCommand
    {
        #region Attributes
        private EntityService entityService;
        private NetworkCommandSender sender = new();
        #endregion

        #region Properties
        public string Group { get; private set; }
        #endregion

        public EntityNetworkHandler() { }

        #region Methods
        public void BindService(
            EntityService service, 
            NetworkService network)
        {
            entityService = service;
            sender.BindNetwork(network);
        }

        public void OnEntitySpawned(
            EntityRuntimeDTO dto)
        {
            entityService.OnEntityAdded(dto);
        }

        public void OnEntityDespawned(
            string id)
        {
            entityService.OnEntityRemoved(id);
        }

        public void OnEntityMoved(
            EntityMovedDTO dto)
        {
            entityService.OnEntityMoved(dto);
        }

        public void OnPlayerAppearanceChanged(
            PlayerAppearanceChangedDTO dto)
        {
            entityService.OnPlayerAppearanceUpdated(dto);
        }
        #endregion
    }
}
