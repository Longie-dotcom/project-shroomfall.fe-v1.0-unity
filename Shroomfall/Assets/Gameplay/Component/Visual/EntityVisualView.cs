using UnityEngine;

public class EntityVisualView : VisualView
{
    #region Attributes
    [Header("Renderers")]
    [SerializeField] private SpriteRenderer skinRenderer;
    #endregion

    #region Properties
    #endregion

    #region Methods
    public void ApplyAppearance(
        EntityPartFrame skin,
        
        Color skinColor)
    {
        bodyParts.Clear();

        AddBodyPart(skinRenderer, skin);

        skinRenderer.color = skinColor;

        animationTimer = 0f;
    }
    #endregion
}

