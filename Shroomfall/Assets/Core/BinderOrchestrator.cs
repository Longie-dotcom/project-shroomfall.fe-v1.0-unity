using Assets.Core;
using Assets.Service;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BinderOrchestrator : MonoBehaviour
{
    #region Attributes    
    private GameService gameService;

    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TMP_Text stepText;
    [SerializeField] private Image progressBar;

    private ComponentBinder[] currentBinders;
    private bool isBinding = false;
    #endregion

    #region Properties
    public static BinderOrchestrator Instance;
    #endregion

    #region Methods
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Hide();
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Listen to all scene loads
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private IEnumerator Start()
    {
        yield return EnsureGameServiceReady();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(
        Scene scene, 
        LoadSceneMode mode)
    {
        if (isBinding)
            return;

        Show();
        StartCoroutine(BindAllBinders());
    }

    private IEnumerator BindAllBinders()
    {
        isBinding = true;

        // Wait exactly 1.5 seconds for Unity to stabilize
        yield return new WaitForSeconds(1.5f);

        // Find all binders in the current scene
        currentBinders = FindObjectsByType<ComponentBinder>(FindObjectsSortMode.None);

        int total = currentBinders.Length;
        int completed = 0;

        foreach (var binder in currentBinders)
        {
            // Show the step name
            stepText.text = binder.StepName;

            // Wait for the binder to finish binding its services
            yield return binder.BindAllServices();

            completed++;
            progressBar.fillAmount = Mathf.Clamp01((float)completed / total);
        }

        // Loading done
        Hide();

        yield return EnsureGameServiceReady();

        gameService.NotifySceneReady();

        isBinding = false;
    }

    private IEnumerator EnsureGameServiceReady()
    {
        if (gameService == null)
        {
            yield return new WaitUntil(() =>
                ServiceLocator.IsRegistered<GameService>() &&
                ServiceLocator.Get<GameService>().IsInitialized);

            gameService = ServiceLocator.Get<GameService>();
        }
    }

    private void Show()
    {
        canvasGroup.alpha = 1;
        canvasGroup.blocksRaycasts = true;
    }

    private void Hide()
    {
        canvasGroup.alpha = 0;
        canvasGroup.blocksRaycasts = false;
    }
    #endregion
}

