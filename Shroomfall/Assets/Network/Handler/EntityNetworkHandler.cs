using Assets.Network.Interface.Command;
using Assets.Network.Interface.Receiver;
using Assets.Service;
using Contract.DTO.Feature.Game.Response;
using Contract.DTO.Runtime.EntityDomain;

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

        #region Methods
        public void BindService(
            EntityService service, 
            NetworkService network)
        {
            entityService = service;
            sender.BindNetwork(network);
        }

        public void OnEntitySpawned(
            EntityInstanceDTO dto)
        {
            entityService.OnEntityAdded(dto);
        }

        public void OnEntityDespawned(
            string id)
        {
            entityService.OnEntityRemoved(id);
        }

        public void OnEntityActed(
            EntityActedDTO dto)
        {
            entityService.OnEntityActed(dto);
        }

        public void OnPlayerAppearanceChanged(
            EntityAppearanceChangedDTO dto)
        {
            entityService.OnPlayerAppearanceUpdated(dto);
        }

        public void OnEntityVitalChanged(
            EntityVitalChangedDTO dto)
        {
            throw new System.NotImplementedException();
        }
        #endregion
    }
}
