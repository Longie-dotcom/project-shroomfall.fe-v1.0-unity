using Assets.Gameplay.Entity;
using Assets.Service;
using Assets.Utility;
using System.Collections;
using UnityEngine;

public class EntityBinder : ComponentBinder
{
    #region Attributes
    [Header("Player Entity Appearance Catalogs")]
    [SerializeField] private EntityPartCatalog hairCatalog;
    [SerializeField] private EntityPartCatalog glassesCatalog;
    [SerializeField] private EntityPartCatalog shirtCatalog;
    [SerializeField] private EntityPartCatalog pantCatalog;
    [SerializeField] private EntityPartCatalog shoeCatalog;
    [SerializeField] private EntityPartCatalog eyesCatalog;
    [SerializeField] private EntityPartCatalog skinCatalog;
    [SerializeField] private EntityPartCatalog itemCatalog;

    [SerializeField] private PlayerLocalView playerLocalPrefab;
    [SerializeField] private PlayerView playerPrefab;
    [SerializeField] private CreatureView creaturePrefab;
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
            playerLocalPrefab,
            playerPrefab,
            creaturePrefab,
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
