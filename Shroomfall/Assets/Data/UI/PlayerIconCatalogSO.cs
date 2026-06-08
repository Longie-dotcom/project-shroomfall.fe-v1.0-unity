using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerIconAsset
{
    public string playerId;
    public Sprite icon;
}

[CreateAssetMenu(menuName = "UI/Player Icon Catalog")]
public class PlayerIconCatalogSO : ScriptableObject
{
    #region Attributes
    [SerializeField]
    private List<PlayerIconAsset> playerIcons;
    private Dictionary<string, PlayerIconAsset> lookup;
    #endregion

    #region Methods
    private void OnEnable()
    {
        BuildLookup();
    }

    public void BuildLookup()
    {
        lookup = new Dictionary<string, PlayerIconAsset>();

        if (playerIcons == null)
            return;

        foreach (var d in playerIcons)
        {
            if (d == null || string.IsNullOrEmpty(d.playerId))
                continue;

            lookup[d.playerId] = d;
        }
    }

    public bool TryGet(
        string id, 
        out PlayerIconAsset asset)
    {
        if (lookup == null)
            BuildLookup();

        return lookup.TryGetValue(id, out asset);
    }

    public IReadOnlyList<PlayerIconAsset> GetAll()
    {
        return playerIcons;
    }
    #endregion
}