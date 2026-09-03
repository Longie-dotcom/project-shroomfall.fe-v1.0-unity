using Assets.Service;
using Assets.UI.Screen.JoinCombat;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class JoinCombatBinder : ComponentBinder
{
    #region Attributes
    [SerializeField]
    private JoinCombatView joinCombatView;
    private JoinCombatPresenter joinCombatPresenter;

    private UIService uiService;
    private GameService gameService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return UILocalizationTable.Get("join-combat-binder.step-name"); }
    }
    #endregion

    #region Methods
    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<UIService>(ui => { uiService = ui; });
        yield return BindWhenReady<GameService>(game => { gameService = game; });

        // Resolve dependencies
        joinCombatPresenter = new JoinCombatPresenter(
            uiService,
            gameService,
            joinCombatView);

        GameLogger.Info(Channel.System, $"[{nameof(JoinCombatPresenter)}] Combat Join UI components binded successfully");
    }

    private void OnDestroy()
    {
        joinCombatPresenter?.Dispose();
    }
    #endregion
}

