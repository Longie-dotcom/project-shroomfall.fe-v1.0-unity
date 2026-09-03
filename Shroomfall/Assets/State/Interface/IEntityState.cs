using Contract.DTO.Runtime.EntityDomain;
using Contract.DTO.Runtime.EntityDomain.Component;
using Contract.Enum.EntityDomain;
using System;
using UnityEngine;

namespace Assets.State.Interface
{
    public interface IEntityState
    {
        event Action<EntityInstanceDTO, Vector2?> OnEntityAdded;
        event Action<string, EntityInstanceDTO> OnEntityRemoved;
        event Action<string, Vector2, EntityDirection, EntityAction, string> OnEntityActed;
        event Action<string, AppearanceInstanceDTO> OnEntityAppearanceChanged;
    }
}
