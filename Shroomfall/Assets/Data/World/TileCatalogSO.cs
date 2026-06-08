using Contract.Enum.WorldDomain;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[Serializable]
public class TileAsset
{
    public string tileID;
    public TileBase tile;
    public CellType defaultType;
    public AudioClip stepSFX;
}

[CreateAssetMenu(menuName = "World/Tile Catalog")]
public class TileCatalogSO : ScriptableObject
{
    #region Attributes
    [SerializeField]
    private List<TileAsset> tiles;
    private Dictionary<string, TileAsset> lookup;
    #endregion

    #region Properties
    #endregion

    #region Methods
    private void OnEnable()
    {
        BuildLookup();
    }

    public void BuildLookup()
    {
        lookup = new Dictionary<string, TileAsset>();

        foreach (var t in tiles)
        {
            lookup[t.tileID] = t;
        }
    }

    public bool TryGet(
        string tileID,
        out TileAsset asset)
    {
        return lookup.TryGetValue(
            tileID,
            out asset);
    }

    public IReadOnlyList<TileAsset> GetAll()
    {
        return tiles;
    }
    #endregion
}