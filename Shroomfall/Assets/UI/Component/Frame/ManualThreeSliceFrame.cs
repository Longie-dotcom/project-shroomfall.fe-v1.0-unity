using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class ManualThreeSliceFrame : MonoBehaviour
{
    #region Attributes
    [Header("Sprites")]
    [SerializeField] private Sprite left;
    [SerializeField] private Sprite center;
    [SerializeField] private Sprite right;

    [Header("Configuration")]
    [SerializeField] private float leftWidth = 24f;
    [SerializeField] private float rightWidth = 24f;

    [Header("Tint")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color pressedColor = new Color(0.8f, 0.8f, 0.8f);

    [SerializeField] private Image[] images = new Image[3];
    [SerializeField] private RectTransform[] patches = new RectTransform[3];
    #endregion

    #region Methods
    [ContextMenu("Rebuild Frame")]
    private void RebuildFrame()
    {
        Sprite[] sprites = { left, center, right };

        for (int i = 0; i < 3; i++)
        {
            if (images[i] == null)
                continue;

            images[i].sprite = sprites[i];
            images[i].type = Image.Type.Simple;
            images[i].raycastTarget = false;

            if (sprites[i] != null)
                sprites[i].texture.filterMode = FilterMode.Point;

            if (patches[i] == null)
                patches[i] = images[i].rectTransform;
        }

        ConfigureAnchors();
        ApplyLayout();
    }

    private void ConfigureAnchors()
    {
        // Left
        SetAnchors(0, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f));

        // Center
        SetAnchors(1, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f));

        // Right
        SetAnchors(2, new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f));
    }

    private void SetAnchors(int index, Vector2 min, Vector2 max, Vector2 pivot)
    {
        if (patches[index] == null)
            return;

        patches[index].anchorMin = min;
        patches[index].anchorMax = max;
        patches[index].pivot = pivot;
    }

    private void ApplyLayout()
    {
        // Left
        if (patches[0] != null)
        {
            patches[0].anchoredPosition = Vector2.zero;
            patches[0].sizeDelta = new Vector2(leftWidth, 0);
        }

        // Center
        if (patches[1] != null)
        {
            patches[1].anchoredPosition = Vector2.zero;
            patches[1].offsetMin = new Vector2(leftWidth, 0);
            patches[1].offsetMax = new Vector2(-rightWidth, 0);
        }

        // Right
        if (patches[2] != null)
        {
            patches[2].anchoredPosition = Vector2.zero;
            patches[2].sizeDelta = new Vector2(rightWidth, 0);
        }
    }

    public void SetPressed(bool pressed)
    {
        for (int i = 0; i < images.Length; i++)
        {
            if (images[i] == null)
            {
                continue;
            }

            images[i].color = pressed ? pressedColor : normalColor;
        }
    }
    #endregion
}