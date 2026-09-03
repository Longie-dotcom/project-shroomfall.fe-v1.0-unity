using Assets.Service;
using Assets.UI.Screen.HostCombat;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class HostCombatBinder : ComponentBinder
{
    #region Attributes
    [SerializeField]
    private HostCombatView hostCombatView;
    private HostCombatPresenter hostCombatPresenter;

    [SerializeField]
    private CombatRunCatalogSO combatRunCatalog;

    private UIService uiService;
    private GameService gameService;
    private DefinitionService definitionService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return UILocalizationTable.Get("host-combat-binder.step-name"); }
    }
    #endregion

    #region Methods
    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<UIService>(ui => { uiService = ui; });
        yield return BindWhenReady<GameService>(game => { gameService = game; });
        yield return BindWhenReady<DefinitionService>(definition => { definitionService = definition; });

        // Resolve dependencies
        hostCombatPresenter = new HostCombatPresenter(
            uiService,
            gameService,
            definitionService,
            hostCombatView,
            combatRunCatalog);

        GameLogger.Info(Channel.System, $"[{nameof(HostCombatBinder)}] Combat Host UI components binded successfully");
    }

    private void OnDestroy()
    {
        hostCombatPresenter?.Dispose();
    }
    #endregion
}