using System.Collections;
using Assets.Service;
using Assets.UI.HUD.Inventory;
using Assets.Utility;
using UnityEngine;

public class InventoryBinder : ComponentBinder
{
    #region Attributes
    [SerializeField]
    private InventoryView inventoryView;
    private InventoryPresenter inventoryPresenter;

    private PlayerService playerService;
    private DefinitionService definitionService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return UILocalizationTable.Get("inventory-binder.step-name"); }
    }
    #endregion

    #region Methods
    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<PlayerService>(player => { playerService = player; });
        yield return BindWhenReady<DefinitionService>(definition => { definitionService = definition; });

        // Resolve dependencies
        inventoryPresenter = new InventoryPresenter(
            playerService,
            definitionService,
            inventoryView);

        GameLogger.Info(Channel.System, "HUD: Inventory UI components binded successfully");
    }

    private void OnDestroy()
    {
        inventoryPresenter?.Dispose();
    }
    #endregion
}
