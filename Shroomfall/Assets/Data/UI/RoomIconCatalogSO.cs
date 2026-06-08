using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RoomIconAsset
{
    public string roomId;
    public Sprite icon;
}

[CreateAssetMenu(menuName = "UI/Room Icon Catalog")]
public class RoomIconCatalogSO : ScriptableObject
{
    #region Attributes
    [SerializeField]
    private List<RoomIconAsset> roomIcons;
    private Dictionary<string, RoomIconAsset> lookup;
    #endregion

    #region Methods
    private void OnEnable()
    {
        BuildLookup();
    }

    public void BuildLookup()
    {
        lookup = new Dictionary<string, RoomIconAsset>();

        if (roomIcons == null)
            return;

        foreach (var r in roomIcons)
        {
            if (r == null || string.IsNullOrEmpty(r.roomId))
                continue;

            lookup[r.roomId] = r;
        }
    }

    public bool TryGet(
        string roomID, 
        out RoomIconAsset asset)
    {
        if (lookup == null)
            BuildLookup();

        return lookup.TryGetValue(roomID, out asset);
    }

    public IReadOnlyList<RoomIconAsset> GetAll()
    {
        return roomIcons;
    }
    #endregion
}