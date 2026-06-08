using Assets.Gameplay.Helper;
using Assets.Service;
using Contract.DTO.Runtime;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Gameplay.Entity
{
    public class EntityPresenter : IDisposable
    {
        #region Attributes
        private readonly EntityService entityService;

        private readonly EntityViewFactory entityViewFactory;
        private readonly EntityViewBinder entityViewBinder;

        private readonly Dictionary<string, EntityView> entityViews = new();
        protected bool disposed = false;
        #endregion

        #region Properties
        #endregion

        public EntityPresenter(
            EntityService entityService,
            PlayerService playerService,

            PlayerLocalView playerLocalPrefab,
            PlayerView playerPrefab,
            CreatureView creaturePrefab,
            EntityView entityPrefab)
        {
            this.entityService = entityService;

            entityViewFactory = new EntityViewFactory(
                playerService,
                playerPrefab,
                playerLocalPrefab,
                creaturePrefab,
                entityPrefab);

            entityViewBinder = new EntityViewBinder(
                playerService,
                entityService);

            Bind();
        }

        #region Methods
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;

            // Outbound
            entityService.EntityState.OnEntityAdded -= SpawnEntity;
            entityService.EntityState.OnEntityRemoved -= RemoveEntity;

            entityViews.Clear();
        }

        private void Bind()
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(EntityPresenter));

            // Outbound
            entityService.EntityState.OnEntityAdded += SpawnEntity;
            entityService.EntityState.OnEntityRemoved += RemoveEntity;
        }

        public bool TryGetView(string id, out EntityView view)
        {
            return entityViews.TryGetValue(id, out view);
        }

        private void SpawnEntity(
            EntityRuntimeDTO runtime)
        {
            var view = entityViewFactory.Create(runtime);

            entityViews[runtime.ID] = view;

            entityViewBinder.Bind(view);
        }

        private void RemoveEntity(
            string id,
            EntityRuntimeDTO runtime)
        {
            if (!entityViews.TryGetValue(id, out var view))
                return;

            entityViewBinder.Unbind(view);

            GameObject.Destroy(view.gameObject);

            entityViews.Remove(id);
        }
        #endregion
    }
}
