using Assets.Service;
using Assets.UI.HUD.HUDSetting;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class HUDSettingBinder : ComponentBinder
{
    #region Attributes
    [Header("Asset Catalogs")]
    [SerializeField] private LocaleCatalogSO localeCatalog;

    [SerializeField]
    private HUDSettingView hudSettingView;
    private HUDSettingPresenter hudSettingPresenter;

    private SettingService settingService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return UILocalizationTable.Get("hud-setting-binder.step-name"); }
    }
    #endregion

    #region Methods
    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<SettingService>(setting => { settingService = setting; });

        // Resolve dependencies
        hudSettingPresenter = new HUDSettingPresenter(
            settingService, 
            hudSettingView,
            localeCatalog);

        GameLogger.Info( Channel.System, "HUD: Setting UI components binded successfully");
    }

    private void OnDestroy()
    {
        hudSettingPresenter?.Dispose();
    }
    #endregion
}
