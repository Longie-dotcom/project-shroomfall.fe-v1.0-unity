using TMPro;
using UnityEngine;

public class PlayerVisualView : EntityVisualView
{
    #region Attributes
    [Header("Renderers")]
    [SerializeField] private SpriteRenderer hairRenderer;
    [SerializeField] private SpriteRenderer eyeRenderer;
    [SerializeField] private SpriteRenderer shirtRenderer;
    [SerializeField] private SpriteRenderer pantRenderer;
    [SerializeField] private SpriteRenderer skinRenderer;
    [SerializeField] private SpriteRenderer itemRenderer;
    [SerializeField] private TMP_Text nameText;
    #endregion

    #region Properties
    #endregion

    #region Methods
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
        bodyParts.Clear();

        AddBodyPart(hairRenderer, hair);
        AddBodyPart(eyeRenderer, eyes);
        AddBodyPart(shirtRenderer, shirt);
        AddBodyPart(pantRenderer, pant);
        AddBodyPart(skinRenderer, skin);

        hairRenderer.color = hairColor;
        pantRenderer.color = pantColor;
        skinRenderer.color = skinColor;

        nameText.text = name;
    }

    public void HoldItem(EntityPartFrame item)
    {
        itemParts.Clear();
        AddItemPart(itemRenderer, item);
        itemRenderer.enabled = true;
    }

    protected override void OnItemAfterUsed()
    {
        if (itemRenderer != null)
            itemRenderer.enabled = false;
    }
    #endregion
}

