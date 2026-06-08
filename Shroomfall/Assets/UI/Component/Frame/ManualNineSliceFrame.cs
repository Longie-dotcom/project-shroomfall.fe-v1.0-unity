using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class ManualNineSliceFrame : MonoBehaviour
{
    #region Attributes
    [Header("Corner Sprites")]
    [SerializeField] private Sprite topLeft;     // 78 x 78
    [SerializeField] private Sprite topRight;    // 78 x 78
    [SerializeField] private Sprite bottomLeft;  // 78 x 90
    [SerializeField] private Sprite bottomRight; // 78 x 90

    [Header("Horizontal Edges")]
    [SerializeField] private Sprite topEdge;    // 3 x 78
    [SerializeField] private Sprite bottomEdge; // 3 x 90

    [Header("Vertical Edges")]
    [SerializeField] private Sprite leftEdge;   // 78 x 3
    [SerializeField] private Sprite rightEdge;  // 78 x 3

    [Header("Center Sprite")]
    [SerializeField] private Sprite center;     // 3 x 3

    private RectTransform[] patches = new RectTransform[9];
    private Image[] patchImages = new Image[9];

    [Header("Sprite Configurations")]
    [SerializeField] private float cornerWidth = 78f;

    [SerializeField] private float topRowHeight = 78f;     // Top corners & top edge height
    [SerializeField] private float bottomRowHeight = 90f;  // Bottom corners & bottom edge height

    [SerializeField] private float leftEdgeWidth = 78f;
    [SerializeField] private float rightEdgeWidth = 78f;
    #endregion

    #region Methods
    private void Awake()
    {
        BuildFrameFromSerialized();
    }

    private void BuildFrameFromSerialized()
    {
        Sprite[] sprites = new Sprite[]
        {
            topLeft,  topEdge,    topRight,
            leftEdge, center,     rightEdge,
            bottomLeft, bottomEdge, bottomRight
        };

        string[] names = {
            "TopLeft", "TopEdge", "TopRight",
            "LeftEdge", "Center", "RightEdge",
            "BottomLeft", "BottomEdge", "BottomRight"
        };

        for (int i = 0; i < 9; i++)
        {
            if (sprites[i] == null)
            {
                Debug.LogWarning($"[ManualNineSliceFrame] Missing sprite assignment for segment: {names[i]}");
                continue;
            }

            GameObject piece = new GameObject(names[i], typeof(RectTransform));
            piece.transform.SetParent(transform, false);

            patches[i] = piece.GetComponent<RectTransform>();
            patchImages[i] = piece.AddComponent<Image>();
            patchImages[i].sprite = sprites[i];

            // Forces crisp pixel-perfect rendering loops
            patchImages[i].sprite.texture.filterMode = FilterMode.Point;
            patchImages[i].raycastTarget = false;
        }

        ConfigureDynamicAnchors();
        ApplyLayoutPositions();
    }

    private void ConfigureDynamicAnchors()
    {
        // --- ROW 0: TOP ---
        SetAnchors(0, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1));       // TopLeft
        SetAnchors(1, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1));    // TopEdge
        SetAnchors(2, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1));       // TopRight

        // --- ROW 1: MIDDLE ---
        SetAnchors(3, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f));    // LeftEdge
        SetAnchors(4, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f)); // Center
        SetAnchors(5, new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f));    // RightEdge

        // --- ROW 2: BOTTOM ---
        SetAnchors(6, new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0));       // BottomLeft
        SetAnchors(7, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0));    // BottomEdge
        SetAnchors(8, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0));       // BottomRight
    }

    private void SetAnchors(int idx, Vector2 min, Vector2 max, Vector2 pivot)
    {
        if (patches[idx] == null) return;
        patches[idx].anchorMin = min;
        patches[idx].anchorMax = max;
        patches[idx].pivot = pivot;
    }

    /// <summary>
    /// Applies responsive layout offsets factoring in your custom top and bottom pixel splits.
    /// </summary>
    public void ApplyLayoutPositions()
    {
        // 1. Static Corners (Split heights cleanly)
        if (patches[0] != null) { patches[0].anchoredPosition = Vector2.zero; patches[0].sizeDelta = new Vector2(cornerWidth, topRowHeight); }    // Height = 78
        if (patches[2] != null) { patches[2].anchoredPosition = Vector2.zero; patches[2].sizeDelta = new Vector2(cornerWidth, topRowHeight); }    // Height = 78
        if (patches[6] != null) { patches[6].anchoredPosition = Vector2.zero; patches[6].sizeDelta = new Vector2(cornerWidth, bottomRowHeight); } // Height = 90
        if (patches[8] != null) { patches[8].anchoredPosition = Vector2.zero; patches[8].sizeDelta = new Vector2(cornerWidth, bottomRowHeight); } // Height = 90

        // 2. Horizontally Stretching Edges
        if (patches[1] != null) // Top Edge
        {
            patches[1].anchoredPosition = Vector2.zero;
            patches[1].offsetMin = new Vector2(cornerWidth, -topRowHeight);
            patches[1].offsetMax = new Vector2(-cornerWidth, 0);
            patches[1].sizeDelta = new Vector2(patches[1].sizeDelta.x, topRowHeight);
        }
        if (patches[7] != null) // Bottom Edge
        {
            patches[7].anchoredPosition = Vector2.zero;
            patches[7].offsetMin = new Vector2(cornerWidth, 0);
            patches[7].offsetMax = new Vector2(-cornerWidth, bottomRowHeight);
            patches[7].sizeDelta = new Vector2(patches[7].sizeDelta.x, bottomRowHeight);
        }

        // 3. Vertically Stretching Side Edges (Padded by 78px up top and 90px down bottom)
        if (patches[3] != null) // Left Edge
        {
            patches[3].anchoredPosition = Vector2.zero;
            patches[3].offsetMin = new Vector2(0, bottomRowHeight);
            patches[3].offsetMax = new Vector2(leftEdgeWidth, -topRowHeight);
        }
        if (patches[5] != null) // Right Edge
        {
            patches[5].anchoredPosition = Vector2.zero;
            patches[5].offsetMin = new Vector2(-rightEdgeWidth, bottomRowHeight);
            patches[5].offsetMax = new Vector2(0, -topRowHeight);
        }

        // 4. Fully Dynamic Center Zone (Inward bounds match the asymmetrical corner matrix layout)
        if (patches[4] != null)
        {
            patches[4].offsetMin = new Vector2(cornerWidth, bottomRowHeight);
            patches[4].offsetMax = new Vector2(-cornerWidth, -topRowHeight);
        }
    }
    #endregion
}