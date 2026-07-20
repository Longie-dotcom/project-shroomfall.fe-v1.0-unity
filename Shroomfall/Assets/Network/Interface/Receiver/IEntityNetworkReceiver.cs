using Assets.Network.Interface.Base;
using Contract.DTO.Feature.Game.Response;
using Contract.DTO.Runtime.EntityDomain;

namespace Assets.Network.Interface.Receiver
{
    public interface IEntityNetworkReceiver : INetworkBase
    {
        void OnEntitySpawned(
            EntityInstanceDTO dto);
        void OnEntityDespawned(
            string id);
        void OnEntityActed(
            EntityActedDTO dto);
        void OnPlayerAppearanceChanged(
            EntityAppearanceChangedDTO dto);
        void OnEntityVitalChanged(
            EntityVitalChangedDTO dto);
    }
}
