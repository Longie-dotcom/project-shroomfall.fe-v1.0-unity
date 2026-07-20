using Assets.State.Interface;
using Assets.Utility;
using Contract.DTO.Runtime.EntityDomain;
using Contract.DTO.Runtime.EntityDomain.Component;
using Contract.Enum.EntityDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.State
{
    public class EntityState : IEntityState
    {
        #region Attributes
        private readonly Dictionary<string, EntityInstanceDTO> entities = new();
        #endregion

        #region Properties
        public event Action<EntityInstanceDTO> OnEntityAdded;
        public event Action<string, EntityInstanceDTO> OnEntityRemoved;
        public event Action<string, Vector2, EntityDirection, EntityAction> OnEntityActed;
        public event Action<string, AppearanceInstanceDTO> OnEntityAppearanceChanged; 
        #endregion

        public EntityState() { }

        #region Methods
        public void UnloadEntitiesData()
        {
            foreach (var kvp in new Dictionary<string, EntityInstanceDTO>(entities))
            {
                RemoveEntity(kvp.Key);
                OnEntityRemoved?.Invoke(kvp.Key, kvp.Value);
            }
        }

        public void LoadEntitiesData(
            IEnumerable<EntityInstanceDTO> entityList)
        {
            // Clear existing data
            UnloadEntitiesData();

            // Load into dictionary
            int count = 0;
            foreach (var entity in entityList)
            {
                if (entity == null || string.IsNullOrEmpty(entity.Id)) continue;

                entities[entity.Id] = entity;
                count++;
            }

            // Fire events safely
            foreach (var entity in entities.Values)
            {
                OnEntityAdded?.Invoke(entity);
            }
        }

        public IReadOnlyCollection<EntityInstanceDTO> GetEntities()
        {
            return entities.Values;
        }

        public void AddEntity(
            EntityInstanceDTO entity)
        {
            if (entities.ContainsKey(entity.Id)) return;
            entities[entity.Id] = entity;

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

                var transformComp = entity.Components.OfType<TransformInstanceDTO>().FirstOrDefault();

                if (transformComp != null)
                {
                    transformComp.Position.X = position.x;
                    transformComp.Position.Y = position.y;
                    transformComp.FacingDirection = dir;
                    transformComp.CurrentAction = action;
                }
            }
        }

        public void UpdateEntityAppearance(
            string id,
            AppearanceInstanceDTO dto)
        {
            if (!TryGetEntity(id, out var entity))
                return;

            var existingAppearance = entity.Components.OfType<AppearanceInstanceDTO>().FirstOrDefault();

            if (existingAppearance != null)
            {
                existingAppearance.SkinID = dto.SkinID;
                existingAppearance.SkinColor = dto.SkinColor;
            }
            else
            {
                entity.Components.Add(dto);
            }

            // Notify presenter/view
            OnEntityAppearanceChanged?.Invoke(id, dto);
        }

        private bool TryGetEntity(
            string id, out
            EntityInstanceDTO entity)
        {
            return entities.TryGetValue(id, out entity);
        }
        #endregion
    }
}
