using Contract.DTO.Runtime;
using System;

namespace Assets.State.Interface
{
    public interface IPlayerState
    {
        bool HasJoined { get; }
        PlayerRuntimeDTO PlayerRuntime { get; }

        event Action OnPlayerDataReady;
        event Action OnPlayerDataUnloaded;
        event Action OnPlayerLogout;
        event Action OnPlayerForcedLogout;
    }
}
