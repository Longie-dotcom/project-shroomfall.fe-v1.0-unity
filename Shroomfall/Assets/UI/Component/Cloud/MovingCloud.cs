using UnityEngine;

public class MovingCloud : MonoBehaviour
{
    private RectTransform rectTransform;
    private Vector2 targetPosition;
    private float speed;
    private bool isInitialized = false;

    public void Initialize(Vector2 startPos, Vector2 endPos, float movementSpeed)
    {
        rectTransform = GetComponent<RectTransform>();
        rectTransform.anchoredPosition = startPos;

        targetPosition = endPos;
        speed = movementSpeed;
        isInitialized = true;
    }

    private void Update()
    {
        if (!isInitialized) return;

        // Shift position rightwards uniformly over frame updates
        Vector2 currentPos = rectTransform.anchoredPosition;
        float step = speed * Time.deltaTime;

        currentPos.x = Mathf.MoveTowards(currentPos.x, targetPosition.x, step);
        rectTransform.anchoredPosition = currentPos;

        // Safely destroy object container once it steps off-screen completely
        if (Mathf.Approximately(currentPos.x, targetPosition.x))
        {
            Destroy(gameObject);
        }
    }
}