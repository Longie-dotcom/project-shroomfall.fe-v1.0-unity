using Assets.Service;
using Assets.Utility;
using UnityEngine;

namespace Assets.Gameplay.Helper.Binder
{
    public class InputBinder
    {
        #region Attributes
        private readonly PlayerService playerService;
        #endregion

        #region Properties
        #endregion

        public InputBinder(
            PlayerService playerService)
        {
            this.playerService = playerService;
        }

        #region Methods
        public void Bind(PlayerLocalView view)
        {
            view.OnMoved += OnMoved;
        }

        public void Unbind(PlayerLocalView view)
        {
            view.OnMoved -= OnMoved;
        }

        public void OnMoved(
            Vector2 direction)
        {
            AsyncHelper.Run(async () =>
            {
                await playerService.MoveAsync(direction);
            });
        }
        #endregion
    }
}