using Assets.Service;
using Assets.UI.Screen.SessionRegistry;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class CreateSessionBinder : ComponentBinder
{
    #region Attributes
    [SerializeField]
    private CreateSessionView createSessionView;
    private CreateSessionPresenter createSessionPresenter;

    [SerializeField]
    private RoomCatalogSO roomCatalogSO;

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
        createSessionPresenter = new CreateSessionPresenter(
            uiService,
            sessionService,
            gameService,
            definitionService,
            createSessionView,
            roomCatalogSO);

        GameLogger.Info(Channel.System, $"[{nameof(CreateSessionBinder)}] Session Registry UI components binded successfully");
    }

    private void OnDestroy()
    {
        createSessionPresenter?.Dispose();
    }
    #endregion
}