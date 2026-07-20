using Contract.Enum.EntityDomain;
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
    [SerializeField] private ScrollCollector skinScroll;

    [Header("Colors")]
    [SerializeField] private HSVCollector skinColorCollector;

    [Header("Preview")]
    [SerializeField] private EntityPreviewView preview;
    #endregion

    #region Properties
    public event Action OnFinishClicked;
    public event Action OnSkinToLeftClicked;
    public event Action OnSkinToRightClicked;
    public event Action OnViewShown;
    public event Action<string> OnSkinChanged;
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
        skinScroll.OnValueChanged += v => OnSkinChanged?.Invoke(v);

        // Colors
        skinColorCollector.OnColorChanged += c => OnSkinColorChanged?.Invoke(c);
    }

    void OnEnable()
    {
        OnViewShown?.Invoke();
    }

    public void ApplyCurrentSelection(
        string skinId,
        Color skinColor)
    {
        skinScroll.SetCurrentByID(skinId);
        skinColorCollector.SetCurrentByColor(skinColor);
    }

    public void SetSkinValues(
        List<ScrollValue> values, int startIndex = 0)
    {
        skinScroll.SetValues(values, startIndex);
    }

    public void SetSkinPreview(
        EntityAsset entity,
        Color color,
        EntityDirection direction)
    {
        preview.Apply(entity, color, direction);
    }

    public void SetInteractable(
        bool interactable)
    {
        finishButton.interactable = interactable;
    }
    #endregion
}
