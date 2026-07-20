using Assets.Gameplay.Entity;
using Assets.Service;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class EntityBinder : ComponentBinder
{
    #region Attributes
    [Header("Asset Catalogs")]
    [SerializeField] private EntityCatalogSO skinCatalog;
    [SerializeField] private EntityCatalogSO itemCatalog;

    [SerializeField] private LocalView localView;
    [SerializeField] private EntityView entityPrefab;
    private EntityPresenter entityPresenter;

    private EntityService entityService;
    private PlayerService playerService;
    #endregion

    #region Properties
    public override string StepName
    {
        get { return "Entities Components"; }
    }
    #endregion

    #region Methods

    public override IEnumerator BindAllServices()
    {
        yield return BindWhenReady<EntityService>(entity =>
        {
            entityService = entity;
        });

        yield return BindWhenReady<PlayerService>(player =>
        {
            playerService = player;
        });

        // Resolve dependencies
        entityPresenter = new EntityPresenter(
            entityService,
            playerService,
            skinCatalog, 
            itemCatalog,
            localView,
            entityPrefab);

        GameLogger.Info(
            Channel.System,
            "Entity components bound successfully");
    }

    private void OnDestroy()
    {
        entityPresenter?.Dispose();
    }
    #endregion
}
