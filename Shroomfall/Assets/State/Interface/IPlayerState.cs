using Contract.DTO.Runtime;
using System;

namespace Assets.State.Interface
{
    public interface IPlayerState
    {
        bool HasJoined { get; }
        string SelectedInventoryItemID { get; set; }

        string PlayerInstanceID { get; }
        PlayerRuntimeDTO Runtime { get; }

        event Action OnPlayerLogout;
        event Action OnPlayerForcedLogout;
        event Action OnInventoryChanged;
    }
}
