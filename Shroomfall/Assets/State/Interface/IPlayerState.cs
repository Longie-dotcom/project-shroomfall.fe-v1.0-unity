using Contract.DTO.Runtime.EntityDomain;
using Contract.DTO.Runtime.EntityDomain.Component;
using Contract.DTO.Runtime.MetaDomain;
using Contract.Enum.MetaDomain.Item;
using System;

namespace Assets.State.Interface
{
    public interface IPlayerState
    {
        bool HasJoined { get; }
        string SelectedInventoryItemID { get; set; }

        EntityInstanceDTO Runtime { get; }

        event Action<CharacteristicInstanceDTO> OnCharacteristicSync;
        event Action OnInventoryChanged;
        event Action<ItemInventorySyncEvent, ItemInstanceDTO> OnInventoryItemUpdated;
    }
}
