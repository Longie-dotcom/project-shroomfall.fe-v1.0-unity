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

    private UIService uiService;
    private GameService gameService;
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
        yield return BindWhenReady<UIService>(ui => { uiService = ui; });
        yield return BindWhenReady<GameService>(game => { gameService = game; });

        // Resolve dependencies
        hudUtilsPresenter = new HUDUtilsPresenter(
            uiService,
            gameService,
            hudUtilsView);

        GameLogger.Info(Channel.System, "HUD: Utils UI components binded successfully");
    }

    private void OnDestroy()
    {
        hudUtilsPresenter?.Dispose();
    }
    #endregion
}
