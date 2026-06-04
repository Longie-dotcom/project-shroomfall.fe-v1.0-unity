using Contract.DTO.Runtime;
using System;

namespace Assets.State.Interface
{
    public interface IEntityState
    {
        event Action<EntityRuntimeDTO> OnEntityAdded;
        event Action<string, EntityRuntimeDTO> OnEntityRemoved;
    }
}
