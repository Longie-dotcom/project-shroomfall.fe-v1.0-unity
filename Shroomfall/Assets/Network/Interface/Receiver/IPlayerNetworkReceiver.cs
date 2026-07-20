using Assets.Network.Interface.Base;
using Contract.DTO.Feature.Game.Response;
using Contract.DTO.Runtime.EntityDomain.Component;

namespace Assets.Network.Interface.Receiver
{
    public interface IPlayerNetworkReceiver : INetworkBase
    {
        void OnPlayerCharacteristicSync(
            CharacteristicInstanceDTO dto);
        void OnInventoryItemChanged(
            InventoryItemChangedDTO dto);
        void OnInventoryCleared();
    }
}
