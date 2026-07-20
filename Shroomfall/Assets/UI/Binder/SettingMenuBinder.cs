using Assets.Service;
using Assets.UI.Screen.SettingMenu;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class SettingMenuBinder : ComponentBinder
{
    #region Attributes
    [Header("Asset Catalogs")]
    [SerializeField] private LocaleCatalogSO localeCatalog;

    [SerializeField]
    private SettingMenuView settingMenuView;
    private SettingMenuPresenter settingMenuPresenter;

    private GameService gameService;
    private UIService uiService;
    private SettingService settingService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return UILocalizationTable.Get("setting-menu-binder.step-name"); }
    }
    #endregion

    #region Methods
    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<GameService>(game => { gameService = game; });
        yield return BindWhenReady<UIService>(ui => { uiService = ui; });
        yield return BindWhenReady<SettingService>(setting => { settingService = setting; });

        // Resolve dependencies
        settingMenuPresenter = new SettingMenuPresenter(
            gameService,
            uiService,
            settingService,
            settingMenuView,
            localeCatalog);

        GameLogger.Info(Channel.System, $"[{nameof(SettingMenuBinder)}] Setting Menu UI components binded successfully");
    }

    private void OnDestroy()
    {
        settingMenuPresenter?.Dispose();
    }
    #endregion
}