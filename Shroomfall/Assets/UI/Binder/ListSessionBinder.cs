using Assets.Service;
using Assets.UI.Screen.ListSession;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class ListSessionBinder : ComponentBinder
{
    #region Attributes
    [SerializeField]
    private ListSessionView listSessionView;
    private ListSessionPresenter listSessionPresenter;

    private UIService uiService;
    private SessionService sessionService;
    private GameService gameService;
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

        // Resolve dependencies
        listSessionPresenter = new ListSessionPresenter(
            uiService,
            sessionService,
            gameService,
            listSessionView);

        GameLogger.Info(Channel.System, $"[{nameof(ListSessionBinder)}] Session Registry UI components binded successfully");
    }

    private void OnDestroy()
    {
        listSessionPresenter?.Dispose();
    }
    #endregion
}