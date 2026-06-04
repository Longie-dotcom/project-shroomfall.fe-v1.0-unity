using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CustomizeCharacterView : MonoBehaviour
{
    #region Attributes
    [Header("Buttons")]
    [SerializeField] private Button finishButton;
    [SerializeField] private Button skinToLeftButton;
    [SerializeField] private Button skinToRightButton;

    [Header("Scrolls")]
    [SerializeField] private ScrollCollector hairScroll;
    [SerializeField] private ScrollCollector eyesScroll;
    [SerializeField] private ScrollCollector shirtScroll;
    [SerializeField] private ScrollCollector pantScroll;

    [Header("HSVs")]
    [SerializeField] private HSVCollector hairColorCollector;
    [SerializeField] private HSVCollector pantColorCollector;
    [SerializeField] private HSVCollector skinColorCollector;

    [Header("Previews")]
    [SerializeField] private Image hair;
    [SerializeField] private Image eyes;
    [SerializeField] private Image shirt;
    [SerializeField] private Image pant;
    [SerializeField] private Image skin;
    #endregion

    #region Properties
    public event Action OnFinishClicked;
    public event Action OnSkinToLeftClicked;
    public event Action OnSkinToRightClicked;
    public event Action OnViewShown;

    public event Action<string> OnHairChanged;
    public event Action<string> OnEyesChanged;
    public event Action<string> OnShirtChanged;
    public event Action<string> OnPantChanged;

    public event Action<Color> OnHairColorChanged;
    public event Action<Color> OnPantColorChanged;
    public event Action<Color> OnSkinColorChanged;
    #endregion

    #region Methods
    void Awake()
    {
        // Button
        finishButton.onClick.AddListener(() => OnFinishClicked?.Invoke());
        skinToLeftButton.onClick.AddListener(() => OnSkinToLeftClicked?.Invoke());
        skinToRightButton.onClick.AddListener(() => OnSkinToRightClicked?.Invoke());

        // Scrolls
        hairScroll.OnValueChanged += v => OnHairChanged?.Invoke(v);
        eyesScroll.OnValueChanged += v => OnEyesChanged?.Invoke(v);
        shirtScroll.OnValueChanged += v => OnShirtChanged?.Invoke(v);
        pantScroll.OnValueChanged += v => OnPantChanged?.Invoke(v);

        // Colors
        hairColorCollector.OnColorChanged += c => OnHairColorChanged?.Invoke(c);
        pantColorCollector.OnColorChanged += c => OnPantColorChanged?.Invoke(c);
        skinColorCollector.OnColorChanged += c => OnSkinColorChanged?.Invoke(c);
    }

    void Start()
    {

    }

    void Update()
    {

    }

    void OnEnable()
    {
        OnViewShown?.Invoke();
    }

    public void ApplyCurrentSelection(
        string hairId,
        string eyesId,
        string shirtId,
        string pantId,

        Color hairColor,
        Color pantColor,
        Color skinColor)
    {
        hairScroll.SetCurrentByID(hairId);
        eyesScroll.SetCurrentByID(eyesId);
        shirtScroll.SetCurrentByID(shirtId);
        pantScroll.SetCurrentByID(pantId);

        hairColorCollector.SetCurrentByColor(hairColor);
        pantColorCollector.SetCurrentByColor(pantColor);
        skinColorCollector.SetCurrentByColor(skinColor);
    }

    public void SetHairValues(
        List<ScrollValue> values, int startIndex = 0)
    {
        hairScroll.SetValues(values, startIndex);
    }

    public void SetEyesValues(
        List<ScrollValue> values, int startIndex = 0)
    {
        eyesScroll.SetValues(values, startIndex);
    }

    public void SetShirtValues(
        List<ScrollValue> values, int startIndex = 0)
    {
        shirtScroll.SetValues(values, startIndex);
    }

    public void SetPantValues(
        List<ScrollValue> values, int startIndex = 0)
    {
        pantScroll.SetValues(values, startIndex);
    }

    public void SetHairPreview(
        Sprite sprite,
        Color color)
    {
        hair.sprite = sprite;
        hair.color = color;
        hair.enabled = sprite != null;
    }

    public void SetEyesPreview(
        Sprite sprite)
    {
        eyes.sprite = sprite;
        eyes.enabled = sprite != null;
    }

    public void SetShirtPreview(
        Sprite sprite)
    {
        shirt.sprite = sprite;
        shirt.enabled = sprite != null;
    }

    public void SetPantPreview(
        Sprite sprite, 
        Color color)
    {
        pant.sprite = sprite;
        pant.color = color;
        pant.enabled = sprite != null;
    }

    public void SetSkinPreview(
        Sprite sprite, 
        Color color)
    {
        skin.sprite = sprite;
        skin.color = color;
        skin.enabled = sprite != null;
    }

    public void SetFinishButtonEnabled(
        bool enabled)
    {
        if (finishButton == null)
            return;

        finishButton.interactable = enabled;
    }
    #endregion
}
