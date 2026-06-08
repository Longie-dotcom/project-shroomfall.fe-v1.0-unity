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
        public bool HasJoined { get { return string.IsNullOrEmpty(PlayerInstanceID); } }
        public string SelectedInventoryItemID { get; set; }

        public string PlayerInstanceID { get; private set; }
        public PlayerRuntimeDTO Runtime { get; private set; }

        public event Action OnPlayerLogout;
        public event Action OnPlayerForcedLogout;
        public event Action OnInventoryChanged;
        #endregion

        #region Methods
        public void SetPlayerEntityID(
            string playerInstanceId)
        {
            PlayerInstanceID = playerInstanceId;
        }

        public void LoadPlayerData(
            PlayerRuntimeDTO runtime)
        {
            Runtime = runtime;
        }

        public void UnloadPlayerData()
        {
            PlayerInstanceID = null;
            Runtime = null;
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

        public void ItemAdded()
        {

        }

        public void ItemRemoved()
        {

        }
        #endregion
    }
}
