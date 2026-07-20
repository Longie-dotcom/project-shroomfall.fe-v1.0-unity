using Assets.Service;
using Assets.UI.Common.Loading;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class LoadingBinder : ComponentBinder
{
    #region Attributes
    [SerializeField]
    private LoadingView loadingView;
    private LoadingPresenter loadingPresenter;

    private UIService uiService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return UILocalizationTable.Get("loading-binder.step-name"); }
    }
    #endregion

    #region Methods
    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<UIService>(ui => { uiService = ui; });

        // Resolve dependencies
        loadingPresenter = new LoadingPresenter(
            uiService,
            loadingView);

        GameLogger.Info(Channel.System, $"[{nameof(LoadingBinder)}] Loading UI components binded successfully");
    }

    private void OnDestroy()
    {
        loadingPresenter?.Dispose();
    }
    #endregion
}
