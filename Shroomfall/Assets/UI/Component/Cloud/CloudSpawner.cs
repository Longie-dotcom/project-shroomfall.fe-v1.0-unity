using UnityEngine;

public class CloudSpawner : MonoBehaviour
{
    [Header("Assets")]
    [Tooltip("Assign your cloud Sprites here")]
    [SerializeField] private Sprite[] cloudSprites;

    [Header("Spawn Settings")]
    [SerializeField] private float minSpawnInterval = 3f;
    [SerializeField] private float maxSpawnInterval = 7f;

    [Header("Movement Settings")]
    [SerializeField] private float minSpeed = 20f;   // Pixels per second
    [SerializeField] private float maxSpeed = 50f;

    [Header("Visual Layout")]
    [Tooltip("Min and Max height variance relative to Canvas center")]
    [SerializeField] private Vector2 heightRange = new Vector2(-200f, 300f);
    [SerializeField] private Vector2 scaleRange = new Vector2(0.8f, 1.3f);

    [Header("Opacity (Alpha)")]
    [Range(0f, 1f)][SerializeField] private float minOpacity = 0.1f;
    [Range(0f, 1f)][SerializeField] private float maxOpacity = 0.5f;

    [Header("Pre-Warm Initial Layout")]
    [Tooltip("How many clouds should already be spread out on screen when starting")]
    [Range(1, 10)][SerializeField] private int initialCloudCount = 4;

    private RectTransform canvasRect;
    private float nextSpawnTime;

    private void Awake()
    {
        canvasRect = GetComponent<RectTransform>();
    }

    private void Start()
    {
        // 1. Scatter clouds across the screen immediately on startup
        PreWarmScreenClouds();

        // 2. Set up the ongoing regular spawn timer
        CalculateNextSpawnTime();
    }

    private void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            // Spawn a fresh cloud from the far left side
            SpawnCloud(spawnOffscreenLeft: true, progressPercent: 0f);
            CalculateNextSpawnTime();
        }
    }

    /// <summary>
    /// Spreads clouds evenly across the screen width at start using segmented zones
    /// to keep them strictly separated from each other.
    /// </summary>
    private void PreWarmScreenClouds()
    {
        float totalWidth = canvasRect.rect.width;

        // Divide the total width into segments based on cloud count
        // (e.g., if count is 4, each zone takes up 25% of the screen width)
        float zoneWidth = totalWidth / initialCloudCount;

        for (int i = 0; i < initialCloudCount; i++)
        {
            // Calculate a percentage progress across the screen for this zone
            // We randomize within each zone's boundaries so it doesn't look like a uniform grid
            float randomPercentageInZone = (i + Random.Range(0.15f, 0.85f)) / initialCloudCount;

            // Spawn the cloud directly inside its designated zone on the screen
            SpawnCloud(spawnOffscreenLeft: false, progressPercent: randomPercentageInZone);
        }
    }

    private void SpawnCloud(bool spawnOffscreenLeft, float progressPercent)
    {
        if (cloudSprites == null || cloudSprites.Length == 0) return;

        // Create UI Image setup
        GameObject cloudGo = new GameObject("Cloud_Procedural", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        cloudGo.transform.SetParent(transform, false);

        RectTransform cloudRect = cloudGo.GetComponent<RectTransform>();
        UnityEngine.UI.Image cloudImage = cloudGo.GetComponent<UnityEngine.UI.Image>();

        cloudRect.anchorMin = new Vector2(0.5f, 0.5f);
        cloudRect.anchorMax = new Vector2(0.5f, 0.5f);
        cloudRect.pivot = new Vector2(0.5f, 0.5f);

        Sprite chosenSprite = cloudSprites[Random.Range(0, cloudSprites.Length)];
        cloudImage.sprite = chosenSprite;
        cloudImage.SetNativeSize();

        // Visual Randomization
        float randomAlpha = Random.Range(minOpacity, maxOpacity);
        Color imageColor = cloudImage.color;
        imageColor.a = randomAlpha;
        cloudImage.color = imageColor;

        float randomScale = Random.Range(scaleRange.x, scaleRange.y);
        cloudRect.localScale = new Vector3(randomScale, randomScale, 1f);

        // Boundary Calculations
        float halfCanvasWidth = canvasRect.rect.width / 2f;
        float cloudWidthOffset = cloudRect.rect.width * randomScale;

        float startX = -halfCanvasWidth - cloudWidthOffset;
        float endX = halfCanvasWidth + cloudWidthOffset;
        float randomY = Random.Range(heightRange.x, heightRange.y);

        Vector2 startPosition = new Vector2(startX, randomY);
        Vector2 endPosition = new Vector2(endX, randomY);

        // Inject movement worker
        MovingCloud cloudWorker = cloudGo.AddComponent<MovingCloud>();
        float randomSpeed = Random.Range(minSpeed, maxSpeed);

        // --- POSITION OVERRIDE FOR INITIAL CLOUDS ---
        if (!spawnOffscreenLeft)
        {
            // Calculate exactly where the cloud belongs based on its zone percentage
            float currentX = Mathf.Lerp(startX, endX, progressPercent);
            startPosition = new Vector2(currentX, randomY);
        }

        cloudWorker.Initialize(startPosition, endPosition, randomSpeed);
    }

    private void CalculateNextSpawnTime()
    {
        nextSpawnTime = Time.time + Random.Range(minSpawnInterval, maxSpawnInterval);
    }
}