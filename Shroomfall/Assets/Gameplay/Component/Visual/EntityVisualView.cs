using UnityEngine;

public class EntityVisualView : VisualView
{
    #region Attributes
    [Header("Renderers")]
    [SerializeField] protected SpriteRenderer skinRenderer;
    #endregion

    #region Properties
    #endregion

    #region Methods
    public void ApplyAppearance(
        EntityPartFrame skin,
        
        Color skinColor)
    {
        ClearBodyParts();

        AddBodyPart(skinRenderer, skin);

        skinRenderer.color = skinColor;
    }
    #endregion
}

