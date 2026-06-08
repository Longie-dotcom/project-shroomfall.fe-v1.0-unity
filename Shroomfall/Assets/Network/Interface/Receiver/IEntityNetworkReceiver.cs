using Assets.Network.Interface.Base;
using Contract.DTO.Game;
using Contract.DTO.Runtime;

namespace Assets.Network.Interface.Receiver
{
    public interface IEntityNetworkReceiver : INetworkBase
    {
        void OnEntitySpawned(
            EntityRuntimeDTO dto);
        void OnEntityDespawned(
            string id);
        void OnEntityActed(
            EntityActedDTO dto);
        void OnPlayerAppearanceChanged(
            PlayerAppearanceChangedDTO dto);
    }
}
