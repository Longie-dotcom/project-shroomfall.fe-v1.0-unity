using Assets.State.Interface;
using Contract.DTO.Runtime;
using Contract.Enum.EntityDomain;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.State
{
    public class EntityState : IEntityState
    {
        #region Attributes
        private readonly Dictionary<string, EntityRuntimeDTO> entities = new();
        #endregion

        #region Properties
        public event Action<EntityRuntimeDTO> OnEntityAdded;
        public event Action<string, EntityRuntimeDTO> OnEntityRemoved;
        public event Action<string, Vector2, EntityDirection, EntityAction> OnEntityActed;
        #endregion

        public EntityState() { }

        #region Methods
        public void UnloadEntitiesData()
        {
            foreach (var kvp in new Dictionary<string, EntityRuntimeDTO>(entities))
            {
                RemoveEntity(kvp.Key);
            }
        }

        public IReadOnlyCollection<EntityRuntimeDTO> GetEntities()
        {
            return entities.Values;
        }

        public void AddEntity(
            EntityRuntimeDTO entity)
        {
            if (entities.ContainsKey(entity.ID)) return;
            entities[entity.ID] = entity;

            OnEntityAdded?.Invoke(entity);
        }

        public void RemoveEntity(
            string id)
        {
            if (!entities.TryGetValue(id, out var entity)) return;
            entities.Remove(id); 

            OnEntityRemoved?.Invoke(id, entity);
        }

        public void UpdateEntityPosition(
            string id, 
            Vector2 position, 
            EntityDirection dir, 
            EntityAction action)
        {
            if (TryGetEntity(id, out var entity))
            {
                // Update visual
                OnEntityActed?.Invoke(id, position, dir, action);

                // Update new position
                entity.Position.X = position.x;
                entity.Position.Y = position.y;
            }
        }

        private bool TryGetEntity(
            string id, out
            EntityRuntimeDTO entity)
        {
            return entities.TryGetValue(id, out entity);
        }
        #endregion
    }
}
