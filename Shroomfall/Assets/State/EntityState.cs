using Assets.State.Interface;
using Contract.DTO.Runtime;
using System;
using System.Collections.Generic;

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

        public bool TryGetEntity(string id, out EntityRuntimeDTO entity)
        {
            return entities.TryGetValue(id, out entity);
        }

        public void AddEntity(EntityRuntimeDTO entity)
        {
            if (entities.ContainsKey(entity.ID)) return;
            entities[entity.ID] = entity;

            // Call MVP to added
            OnEntityAdded?.Invoke(entity);
        }

        public void RemoveEntity(string id)
        {
            if (!entities.TryGetValue(id, out var entity)) return;
            entities.Remove(id); 

            // Call MVP to remove
            OnEntityRemoved?.Invoke(id, entity);
        }
        #endregion
    }
}
