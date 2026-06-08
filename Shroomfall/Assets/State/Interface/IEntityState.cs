using Contract.DTO.Runtime;
using Contract.Enum.EntityDomain;
using System;
using UnityEngine;

namespace Assets.State.Interface
{
    public interface IEntityState
    {
        event Action<EntityRuntimeDTO> OnEntityAdded;
        event Action<string, EntityRuntimeDTO> OnEntityRemoved;
        event Action<string, Vector2, EntityDirection, EntityAction> OnEntityActed;
    }
}
