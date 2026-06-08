using UnityEngine;

public class PlayerView : CreatureView
{
    #region Attributes
    [Header("Visual Views")]
    [SerializeField] protected PlayerVisualView visualView;
    #endregion

    #region Properties
    #endregion

    #region Methods
    public void HoldItem(
        EntityPartFrame item)
    {
        visualView.HoldItem(item);
    }

    public void ApplyAppearance(
        EntityPartFrame hair,
        EntityPartFrame eyes,
        EntityPartFrame shirt,
        EntityPartFrame pant,
        EntityPartFrame skin,

        Color hairColor,
        Color pantColor,
        Color skinColor,
        
        string name)
    {
        visualView.ApplyAppearance(
            hair: hair,
            eyes: eyes,
            shirt: shirt,
            pant: pant,
            skin: skin,

            hairColor: hairColor,
            pantColor: pantColor,
            skinColor: skinColor,
            
            name: name);
    }
    #endregion
}

