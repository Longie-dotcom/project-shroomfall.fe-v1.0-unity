using Assets.Service;
using Assets.UI.HUD.CustomizeCharacter;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class CustomizeCharacterBinder : ComponentBinder
{
    #region Attributes
    [Header("Asset Catalogs")]
    [SerializeField] private EntityCatalogSO skinCatalog;

    [SerializeField]
    private CustomizeCharacterView customizeCharacterView;
    private CustomizeCharacterPresenter customizeCharacterPresenter;

    private PlayerService playerService;
    private UIService uiService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return UILocalizationTable.Get("customize-character-binder.step-name"); }
    }
    #endregion

    #region Methods
    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<UIService>(ui => { uiService = ui; });
        yield return BindWhenReady<PlayerService>(player => { playerService = player; });

        // Resolve dependencies
        customizeCharacterPresenter = new CustomizeCharacterPresenter(
            uiService,
            playerService,
            customizeCharacterView,
            skinCatalog
        );

        GameLogger.Info(Channel.System, "HUD: Customize character UI components binded successfully");
    }

    private void OnDestroy()
    {
        customizeCharacterPresenter?.Dispose();
    }
    #endregion
}

