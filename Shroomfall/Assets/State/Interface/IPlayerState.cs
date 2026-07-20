using Contract.DTO.Runtime.EntityDomain;
using System;

namespace Assets.State.Interface
{
    public interface IPlayerState
    {
        bool HasJoined { get; }
        string SelectedInventoryItemID { get; set; }

        EntityInstanceDTO Runtime { get; }

        event Action OnPlayerLogout;
        event Action OnPlayerForcedLogout;
        event Action OnInventoryChanged;
    }
}
