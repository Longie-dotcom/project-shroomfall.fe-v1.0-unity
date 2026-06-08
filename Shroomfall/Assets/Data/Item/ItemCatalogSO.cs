using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ItemAsset
{
    public string itemID;
    public Sprite icon;
}

[CreateAssetMenu(menuName = "Item/Item Catalog")]
public class ItemCatalogSO : ScriptableObject
{
    #region Attributes
    [SerializeField]
    private List<ItemAsset> items;
    private Dictionary<string, ItemAsset> lookup;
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
        lookup = new Dictionary<string, ItemAsset>();

        foreach (var i in items)
        {
            lookup[i.itemID] = i;
        }
    }

    public bool TryGet(
        string tileID,
        out ItemAsset asset)
    {
        return lookup.TryGetValue(
            tileID,
            out asset);
    }
    #endregion
}