using Assets.State.Interface;
using Contract.DTO.Feature.Design.Response;
using System;

namespace Assets.State
{
    public class DefinitionState : IDefinitionState
    {
        #region Attributes
        #endregion

        #region Properties
        public long Version { get; private set; }

        public DefinitionSnapshotDTO Snapshot { get; private set; }

        public event Action OnChanged;
        #endregion

        public DefinitionState()
        {

        }

        #region Methods
        public void SetSnapshot(
            DefinitionSnapshotDTO snapshot)
        {
            Snapshot = snapshot;
            Version = snapshot.Version;

            OnChanged?.Invoke();
        }

        public void Clear()
        {
            Snapshot = null;
            Version = 0;

            OnChanged?.Invoke();
        }
        #endregion
    }
}