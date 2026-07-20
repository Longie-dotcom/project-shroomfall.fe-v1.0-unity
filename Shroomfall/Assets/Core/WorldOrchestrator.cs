using Assets.Service;
using System.Collections;
using UnityEngine;

namespace Assets.Core
{
    public class WorldOrchestrator : MonoBehaviour
    {
        #region Attributes
        private GameService gameService;
        private GameObject currentRoom;

        [SerializeField]
        private RoomCatalogSO catalog;
        #endregion

        #region Properties
        #endregion

        #region Methods
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private IEnumerator Start()
        {
            yield return new WaitUntil(() =>
                ServiceLocator.IsRegistered<GameService>() &&
                ServiceLocator.Get<GameService>().IsInitialized);

            gameService = ServiceLocator.Get<GameService>();
            gameService.GameState.OnWorldLoaded += OnWorldLoaded;
        }

        private void OnDestroy()
        {
            if (gameService != null)
                gameService.GameState.OnWorldLoaded -= OnWorldLoaded;
        }

        private void OnWorldLoaded(
            string roomdefinitionId)
        {
            if (currentRoom != null)
                Destroy(currentRoom);

            if (!catalog.TryGet(roomdefinitionId, out var asset))
                return;

            currentRoom = Instantiate(asset.roomPrefab);
        }
        #endregion
    }
}
