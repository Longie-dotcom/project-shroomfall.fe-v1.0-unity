using Assets.Service;
using Assets.UI.Common.Toast;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class ToastBinder : ComponentBinder
{
    #region Attributes
    [SerializeField]
    private ToastView toastView;
    private ToastPresenter toastPresenter;

    private UIService uiService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return UILocalizationTable.Get("toast-binder.step-name"); }
    }
    #endregion

    #region Methods
    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<UIService>(ui => { uiService = ui; });

        // Resolve dependencies
        toastPresenter = new ToastPresenter(
            uiService,
            toastView);

        GameLogger.Info(Channel.System, $"[{nameof(ToastBinder)}] Toast UI components binded successfully");
    }

    private void OnDestroy()
    {
        toastPresenter?.Dispose();
    }
    #endregion
}
