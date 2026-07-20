using Assets.Core;
using Assets.Service;
using Assets.Service.Enum;
using Assets.State.Interface;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneOrchestrator : MonoBehaviour
{
    #region Attributes
    private GameService gameService;

    private bool isLoading;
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
        // Wait for GameService
        yield return new WaitUntil(() =>
            ServiceLocator.IsRegistered<GameService>() &&
            ServiceLocator.Get<GameService>().IsInitialized);

        gameService = ServiceLocator.Get<GameService>();
        gameService.GameState.OnRequestedNewScene += OnRequestedNewScene;
    }

    private void OnDestroy()
    {
        if (gameService != null)
            gameService.GameState.OnRequestedNewScene -= OnRequestedNewScene;
    }

    private void OnRequestedNewScene(
        IGameState state)
    {
        if (isLoading)
            return;

        switch (state.PendingPhase)
        {
            case GamePhase.MainMenu:
                StartCoroutine(LoadLobby());
                break;

            case GamePhase.SessionRegistry:
                StartCoroutine(LoadGame());
                break;
        }
    }

    private IEnumerator LoadLobby()
    {
        isLoading = true;
        yield return SceneManager.LoadSceneAsync("LobbyScene", LoadSceneMode.Single);
        isLoading = false;
    }

    private IEnumerator LoadGame()
    {
        isLoading = true;
        yield return SceneManager.LoadSceneAsync("GameScene", LoadSceneMode.Single);
        isLoading = false;
    }
    #endregion
}
