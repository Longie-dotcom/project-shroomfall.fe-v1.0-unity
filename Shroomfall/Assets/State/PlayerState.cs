using Assets.State.Interface;
using Contract.DTO.Runtime.EntityDomain;
using System;

namespace Assets.State
{
    public class PlayerState : IPlayerState
    {
        #region Attributes
        #endregion

        #region Properties
        public bool HasJoined { get { return Runtime != null; } }
        public string SelectedInventoryItemID { get; set; }

        public EntityInstanceDTO Runtime { get; private set; }

        public event Action OnPlayerLogout;
        public event Action OnPlayerForcedLogout;
        public event Action OnInventoryChanged;
        #endregion

        #region Methods
        public void LoadPlayerData(
            EntityInstanceDTO runtime)
        {
            Runtime = runtime;
            OnInventoryChanged?.Invoke();
        }

        public void UnloadPlayerData()
        {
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
        #endregion
    }
}
