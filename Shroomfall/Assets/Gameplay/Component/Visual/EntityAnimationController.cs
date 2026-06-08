using Contract.Enum.EntityDomain;
using System.Collections;
using UnityEngine;

public class EntityAnimationController : MonoBehaviour
{
    #region Attributes
    [SerializeField] private VisualView visualView;
    [SerializeField] private float attackDuration = 0.15f;

    private EntityAction currentAction = EntityAction.IDLE;
    private EntityDirection currentDirection = EntityDirection.DOWN;
    private float animationTimer;
    private bool isActionLocked;
    #endregion

    #region Properties
    #endregion

    #region Methods
    void Update()
    {
        if (isActionLocked) return;

        // 1. Advance your normal animation loop timers
        animationTimer += Time.deltaTime * 5f; // Example fallback speed constant

        // 2. Drive the view cleanly
        int totalFrames = visualView.GetFramesCountForAction(currentAction);
        if (totalFrames > 0)
        {
            // Wrap the timer so it never grows infinitely.
            if (animationTimer >= totalFrames)
            {
                animationTimer %= totalFrames;
            }

            int frameIndex = Mathf.FloorToInt(animationTimer);
            visualView.SetBodyFrame(currentAction, currentDirection, frameIndex);
        }
    }

    public void SetAction(
        EntityAction action)
    {
        if (isActionLocked) return;
        if (currentAction == action) return; // Don't interrupt if it's already playing

        currentAction = action;
        animationTimer = 0f; // CRITICAL: Reset the timer so new animations start on frame 0!
    }

    public void SetDirection(
        EntityDirection direction)
    {
        if (isActionLocked) return; // Prevent snapping directions mid-action sequence

        currentDirection = direction;
    }

    public void TriggerAttack(
        EntityDirection direction)
    {
        StartCoroutine(PlayAttackAnimation(direction));
    }

    // Example inside an Attack State or Animation Controller routine:
    private IEnumerator PlayAttackAnimation(EntityDirection direction)
    {
        // FIX: Explicitly lock the controller and update states so Update() doesn't overwrite frames
        isActionLocked = true;
        currentAction = EntityAction.SWING_SWORD;
        currentDirection = direction;

        int totalFrames = visualView.GetFramesCountForAction(EntityAction.SWING_SWORD);
        float elapsed = 0f;

        while (elapsed < attackDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / attackDuration);

            // Calculate the current active sprite sheet index
            int currentFrame = Mathf.FloorToInt(progress * totalFrames);

            // Frame 0: Wind up (The sword stays completely hidden or sheathed)
            if (currentFrame == 0)
            {
                visualView.SetBodyFrame(EntityAction.SWING_SWORD, direction, currentFrame);
                visualView.ClearItemParts();
            }
            // Frame 1+: Active swing (Render both body and item frames perfectly stacked)
            else
            {
                visualView.SetBodyFrame(EntityAction.SWING_SWORD, direction, currentFrame);
                visualView.SetItemFrame(EntityAction.SWING_SWORD, direction, currentFrame);
            }

            yield return null;
        }

        // Release the state lock and reset safely
        isActionLocked = false;
        currentAction = EntityAction.IDLE;
        animationTimer = 0f;

        visualView.SetBodyFrame(EntityAction.IDLE, direction, 0);
        visualView.ClearItemParts();
    }
    #endregion
}