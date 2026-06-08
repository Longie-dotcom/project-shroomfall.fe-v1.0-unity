using UnityEngine;
using UnityEngine.UI;

public class PlayerVisualUI : MonoBehaviour
{
    #region Attributes
    [SerializeField] private Image skin;
    [SerializeField] private Image hair;
    [SerializeField] private Image eyes;
    [SerializeField] private Image shirt;
    [SerializeField] private Image pant;
    #endregion

    #region Properties
    #endregion

    #region Methods
    public void SetSkin(Sprite sprite, Color color)
    {
        skin.sprite = sprite;
        skin.color = color;
    }

    public void SetHair(Sprite sprite, Color color)
    {
        hair.sprite = sprite;
        hair.color = color;
    }

    public void SetEyes(Sprite sprite)
    {
        eyes.sprite = sprite;
    }

    public void SetShirt(Sprite sprite)
    {
        shirt.sprite = sprite;
    }

    public void SetPant(Sprite sprite, Color color)
    {
        pant.sprite = sprite;
        pant.color = color;
    }

    public void SetAppearance(
        Sprite skinSprite,
        Color skinColor,
        Sprite hairSprite,
        Color hairColor,
        Sprite eyesSprite,
        Sprite shirtSprite,
        Sprite pantSprite,
        Color pantColor)
    {
        SetSkin(skinSprite, skinColor);
        SetHair(hairSprite, hairColor);
        SetEyes(eyesSprite);
        SetShirt(shirtSprite);
        SetPant(pantSprite, pantColor);
    }
    #endregion
}