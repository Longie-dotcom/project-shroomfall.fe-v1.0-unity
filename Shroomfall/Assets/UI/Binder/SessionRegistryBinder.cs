using Assets.Service;
using Assets.UI.Screen.SessionRegistry;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class SessionRegistryBinder : ComponentBinder
{
    #region Attributes
    [Header("Asset Catalogs")]
    [SerializeField] private EntityCatalogSO entityCatalog;
    [SerializeField] private RoomCatalogSO roomCatalog;

    [SerializeField]
    private SessionRegistryView sessionRegistryView;
    private SessionRegistryPresenter sessionRegistryPresenter;

    private UIService uiService;
    private SessionService sessionService;
    private GameService gameService;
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
        yield return BindWhenReady<UIService>(ui => { uiService = ui; });
        yield return BindWhenReady<SessionService>(session => { sessionService = session; });
        yield return BindWhenReady<GameService>(game => { gameService = game; });
        yield return BindWhenReady<DefinitionService>(definition => { definitionService = definition; });

        // Resolve dependencies
        sessionRegistryPresenter = new SessionRegistryPresenter(
            uiService,
            sessionService,
            gameService,
            definitionService,
            sessionRegistryView,
            entityCatalog,
            roomCatalog);

        GameLogger.Info(Channel.System, $"[{nameof(SessionRegistryBinder)}] Session Registry UI components binded successfully");
    }

    private void OnDestroy()
    {
        sessionRegistryPresenter?.Dispose();
    }
    #endregion
}