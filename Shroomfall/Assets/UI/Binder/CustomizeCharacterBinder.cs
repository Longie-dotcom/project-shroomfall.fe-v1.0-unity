using Assets.Service;
using Assets.UI.HUD.CustomizeCharacter;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class CustomizeCharacterBinder : ComponentBinder
{
    #region Attributes
    [Header("Asset Catalogs")]
    [SerializeField] private EntityPartCatalog hairCatalog;
    [SerializeField] private EntityPartCatalog eyesCatalog;
    [SerializeField] private EntityPartCatalog shirtCatalog;
    [SerializeField] private EntityPartCatalog pantCatalog;
    [SerializeField] private EntityPartCatalog skinCatalog;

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
        yield return BindWhenReady<UIService>(ui =>
        {
            uiService = ui;
        });

        yield return BindWhenReady<PlayerService>(player =>
        {
            playerService = player;
        });

        // Resolve dependencies
        customizeCharacterPresenter = new CustomizeCharacterPresenter(
            uiService,
            playerService,
            customizeCharacterView,

            hairCatalog,
            eyesCatalog,
            shirtCatalog,
            pantCatalog,
            skinCatalog
        );

        GameLogger.Info(
            Channel.System,
            "Customize character UI components binded successfully");
    }

    private void OnDestroy()
    {
        customizeCharacterPresenter?.Dispose();
    }
    #endregion
}

