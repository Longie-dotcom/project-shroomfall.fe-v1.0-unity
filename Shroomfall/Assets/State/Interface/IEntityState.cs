using Contract.DTO.Runtime.EntityDomain;
using Contract.DTO.Runtime.EntityDomain.Component;
using Contract.Enum.EntityDomain;
using System;
using UnityEngine;

namespace Assets.State.Interface
{
    public interface IEntityState
    {
        event Action<EntityInstanceDTO> OnEntityAdded;
        event Action<string, EntityInstanceDTO> OnEntityRemoved;
        event Action<string, Vector2, EntityDirection, EntityAction> OnEntityActed;
        event Action<string, AppearanceInstanceDTO> OnEntityAppearanceChanged;
    }
}
