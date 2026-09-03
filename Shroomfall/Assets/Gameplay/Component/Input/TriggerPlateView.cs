using Assets.Core;
using Assets.Gameplay.Enum;
using Assets.Service;
using Assets.Service.Enum;
using UnityEngine;

namespace Assets.Gameplay.Component.Input
{
    internal class TriggerPlateView : MonoBehaviour
    {
        #region Attributes
        [SerializeField] private TriggerPlateType type;
        [SerializeField] private string hubRoomSpatialId;

        private GameService gameService;
        #endregion

        #region Properties
        #endregion

        #region Methods
        private void Awake()
        {
            gameService = ServiceLocator.Get<GameService>();
        }

        public async void Interact()
        {
            switch (type)
            {
                case TriggerPlateType.BackHome:
                    await gameService.BackHome();
                    break;

                case TriggerPlateType.EnterHub:
                    await gameService.EnterHub(hubRoomSpatialId);
                    break;

                case TriggerPlateType.EnterCombat:
                    gameService.PushPhase(GamePhase.JoinCombat);
                    break;
            }
        }
        #endregion
    }
}
