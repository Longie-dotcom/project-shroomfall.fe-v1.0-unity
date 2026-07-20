using Assets.State.Interface;
using Contract.Enum.EntityDomain;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerActView : MonoBehaviour
{
    #region Attributes
    private const float DIR_EPSILON = 0.01f;

    private float moveSendTimer = 0f;
    private float moveSendRate;
    
    private Vector2 lastSentDir = Vector2.zero;
    private bool lastWasMoving = false;
    private EntityDirection currentDirection = EntityDirection.DOWN;
    #endregion

    #region Properties
    // Local Visual Prediction (Zero-latency responsiveness)
    public event Action<EntityDirection, EntityAction> OnUpdatePredictedVisual;

    // HIGH-FREQUENCY ROUTE: Handled by your WebSocket/Real-time Movement System
    public event Action<Vector2> OnMoved;

    // LOW-FREQUENCY ROUTE: Handled by your Inventory/Combat System via HTTP
    public event Action<Vector2> OnItemUsed;

    public event Action OnInteract;
    #endregion

    #region Methods
    void Update()
    {
        if (IsTyping())
            return;

        // 1. Gather Raw Input States
        Vector2 dir = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        ).normalized;

        bool isClicked = Input.GetMouseButtonDown(0);
        bool isMoving = dir != Vector2.zero;
        bool isInteract = Input.GetKeyDown(KeyCode.E);

        if (isMoving)
        {
            currentDirection = Vector2ToDirection(dir, currentDirection);
        }

        if (isInteract)
        {
            OnInteract?.Invoke();
            return;
        }

        // ========================================================
        // 2. RELIABLE TRANSACTION CHANNEL (HTTP / Click Actions)
        // ========================================================
        if (isClicked)
        {
            Vector3 mouse =
                Camera.main.ScreenToWorldPoint(
                    Input.mousePosition);

            mouse.z = 0;

            Vector2 attackDirection =
                (
                    (Vector2)mouse -
                    (Vector2)transform.position
                ).normalized;

            OnItemUsed?.Invoke(
                attackDirection);

            return;
        }

        // ========================================================
        // 3. HIGH-FREQUENCY UNRELIABLE CHANNEL (WebSockets / Movement)
        // ========================================================
        EntityAction action = isMoving ? EntityAction.RUN : EntityAction.IDLE;

        // Drive local animation loops
        OnUpdatePredictedVisual?.Invoke(currentDirection, action);

        moveSendTimer += Time.deltaTime;

        bool directionChanged =
            isMoving &&
            Vector2.SqrMagnitude(dir - lastSentDir) > DIR_EPSILON * DIR_EPSILON;

        bool stateChanged =
            isMoving != lastWasMoving;

        bool shouldSend =
            stateChanged ||
            (isMoving && moveSendTimer >= moveSendRate);

        if (shouldSend)
        {
            moveSendTimer = 0f;
            lastSentDir = dir;
            lastWasMoving = isMoving;

            // Fire the movement update across the high-frequency network bridge
            OnMoved?.Invoke(dir);
        }
    }

    public void ApplySettings(ISettingState settings)
    {
        moveSendRate = settings.MoveSendRate;
    }

    private EntityDirection Vector2ToDirection(Vector2 moveVector, EntityDirection fallback)
    {
        if (moveVector == Vector2.zero) return fallback;

        if (Mathf.Abs(moveVector.y) >= Mathf.Abs(moveVector.x))
        {
            return moveVector.y > 0 ? EntityDirection.UP : EntityDirection.DOWN;
        }
        else
        {
            return moveVector.x > 0 ? EntityDirection.RIGHT : EntityDirection.LEFT;
        }
    }

    private bool IsTyping()
    {
        if (EventSystem.current == null) return false;
        var selected = EventSystem.current.currentSelectedGameObject;
        return selected != null && selected.GetComponent<TMP_InputField>() != null;
    }
    #endregion
}
