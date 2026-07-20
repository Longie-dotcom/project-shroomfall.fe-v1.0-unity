using Contract.DTO.Feature.Design.Response;
using System;

namespace Assets.State.Interface
{
    public interface IDefinitionState
    {
        long Version { get; }

        DefinitionSnapshotDTO Snapshot { get; }

        event Action OnChanged;
    }
}
