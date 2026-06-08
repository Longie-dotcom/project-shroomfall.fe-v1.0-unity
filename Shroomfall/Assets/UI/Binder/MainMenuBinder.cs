using Assets.Service;
using Assets.UI.Screen.SettingMenu;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class MainMenuBinder : ComponentBinder
{
    #region Attributes
    [SerializeField]
    private MainMenuView mainMenuView;
    private MainMenuPresenter mainMenuPresenter;

    private GameService gameService;
    private UIService uiService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return UILocalizationTable.Get("main-menu-binder.step-name"); }
    }
    #endregion

    #region Methods
    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<GameService>(game =>
        {
            gameService = game;
        });

        yield return BindWhenReady<UIService>(ui =>
        {
            uiService = ui;
        });

        // Resolve dependencies
        mainMenuPresenter = new MainMenuPresenter(
            gameService,
            uiService,
            mainMenuView);

        GameLogger.Info(
            Channel.System,
            "Main menu UI components binded successfully");
    }

    private void OnDestroy()
    {
        mainMenuPresenter?.Dispose();
    }
    #endregion
}
