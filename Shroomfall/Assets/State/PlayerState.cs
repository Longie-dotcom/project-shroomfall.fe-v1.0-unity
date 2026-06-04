using Assets.State.Interface;
using Contract.DTO.Runtime;
using System;

namespace Assets.State
{
    public class PlayerState : IPlayerState
    {
        #region Attributes
        #endregion

        #region Properties
        public bool HasJoined { get; private set; }
        public PlayerRuntimeDTO PlayerRuntime { get; private set; }

        public event Action OnPlayerDataReady;
        public event Action OnPlayerDataUnloaded;
        public event Action OnPlayerLogout;
        public event Action OnPlayerForcedLogout;
        #endregion

        public PlayerState()
        {
            HasJoined = false;
        }

        #region Methods
        public void LoadPlayerData(
            PlayerRuntimeDTO runtime)
        {
            if (HasJoined) return;

            // Load data
            PlayerRuntime = runtime;

            // Load scene
            OnPlayerDataReady?.Invoke();
        }

        public void UnloadPlayerData()
        {
            if (!HasJoined) return;

            // Unload data
            PlayerRuntime = null;

            // Trigger unloaded
            OnPlayerDataUnloaded?.Invoke();
        }

        public void Logout()
        {
            if (!HasJoined) return;
            OnPlayerLogout?.Invoke();
        }

        public void ForcedLogout()
        {
            if (!HasJoined) return;
            OnPlayerForcedLogout?.Invoke();
        }
        #endregion
    }
}
