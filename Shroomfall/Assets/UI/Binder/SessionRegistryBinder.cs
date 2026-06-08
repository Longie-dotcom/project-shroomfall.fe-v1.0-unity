using Assets.Service;
using Assets.UI.Screen.SessionRegistry;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class SessionRegistryBinder : ComponentBinder
{
    #region Attributes
    [Header("Asset Catalogs")]
    [SerializeField] private EntityPartCatalog skinCatalog;
    [SerializeField] private EntityPartCatalog hairCatalog;
    [SerializeField] private EntityPartCatalog eyesCatalog;
    [SerializeField] private EntityPartCatalog shirtCatalog;
    [SerializeField] private EntityPartCatalog pantCatalog;

    [SerializeField] private RoomIconCatalogSO roomIconCatalog;
    [SerializeField] private PlayerIconCatalogSO playerIconCatalog;

    [SerializeField]
    private SessionRegistryView sessionRegistryView;
    private SessionRegistryPresenter sessionRegistryPresenter;

    private UIService uiService;
    private GameService gameService;
    private SessionService sessionService;
    private DefinitionService definitionService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return UILocalizationTable.Get("session-registry-binder.step-name"); }
    }
    #endregion

    #region Methods
    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<UIService>(ui =>
        {
            uiService = ui;
        });

        yield return BindWhenReady<GameService>(game =>
        {
            gameService = game;
        });

        yield return BindWhenReady<SessionService>(session =>
        {
            sessionService = session;
        });

        yield return BindWhenReady<DefinitionService>(definition =>
        {
            definitionService = definition;
        });

        // Resolve dependencies
        sessionRegistryPresenter = new SessionRegistryPresenter(
            uiService,
            sessionService,
            gameService,
            definitionService,
            sessionRegistryView,
            skinCatalog,
            hairCatalog,
            eyesCatalog,
            shirtCatalog,
            pantCatalog,
            roomIconCatalog,
            playerIconCatalog);

        GameLogger.Info(
            Channel.System,
            "Session Registry UI components binded successfully");
    }

    private void OnDestroy()
    {
        sessionRegistryPresenter?.Dispose();
    }
    #endregion
}