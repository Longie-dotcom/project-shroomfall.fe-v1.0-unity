using Assets.Network.Interface.Base;
using Contract.DTO.Feature.Game.Response;

namespace Assets.Network.Interface.Receiver
{
    public interface IEntityNetworkReceiver : INetworkBase
    {
        void OnEntitySpawned(
            EntitySpawnedDTO dto);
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
