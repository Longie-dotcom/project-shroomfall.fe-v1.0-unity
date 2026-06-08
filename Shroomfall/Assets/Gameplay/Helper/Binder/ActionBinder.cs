using Assets.Gameplay.Entity;
using Assets.Service;
using Contract.Enum.EntityDomain;
using UnityEngine;

namespace Assets.Gameplay.Helper.Binder
{
    public class ActionBinder
    {
        #region Attributes
        private readonly EntityService entityService;
        private readonly EntityPresenter entityPresenter;
        #endregion

        public ActionBinder(
            EntityService entityService,
            EntityPresenter entityPresenter)
        {
            this.entityService = entityService;
            this.entityPresenter = entityPresenter;
        }

        #region Methods
        public void Bind()
        {
            entityService.EntityState.OnEntityActed += OnEntityActed;
        }

        public void Unbind()
        {
            entityService.EntityState.OnEntityActed -= OnEntityActed;
        }

        private void OnEntityActed(
            string id,
            Vector2 newPosition,
            EntityDirection dir,
            EntityAction action)
        {
            // If the entity doesn't exist on our client frontend, ignore the update
            if (!entityPresenter.TryGetView(id, out var view))
                return;

            // Set action
            view.SetAction(action);

            // Direct Ground Truth Mapping
            view.SetDirection(dir);

            // Pass the network coordinates down to your positioning/interpolation logic
            view.ApplyPosition(newPosition);
        }
        #endregion
    }
}