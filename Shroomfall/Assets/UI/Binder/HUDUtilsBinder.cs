using Assets.Service;
using Assets.UI.HUD.HUDUtils;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class HUDUtilsBinder : ComponentBinder
{
    #region Attributes
    [SerializeField]
    private HUDUtilsView hudUtilsView;
    private HUDUtilsPresenter hudUtilsPresenter;

    private GameService gameService;
    private UIService uiService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return UILocalizationTable.Get("hud-utils-binder.step-name"); }
    }
    #endregion

    #region Methods
    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<GameService>(game => { gameService = game; });
        yield return BindWhenReady<UIService>(ui => { uiService = ui; });

        // Resolve dependencies
        hudUtilsPresenter = new HUDUtilsPresenter(
            gameService,
            uiService,
            hudUtilsView);

        GameLogger.Info(Channel.System, "HUD: Utils UI components binded successfully");
    }

    private void OnDestroy()
    {
        hudUtilsPresenter?.Dispose();
    }
    #endregion
}
