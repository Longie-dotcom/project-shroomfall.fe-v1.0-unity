using Assets.Gameplay.Component.Visual;
using Assets.State.Interface;
using Contract.Enum.EntityDomain;
using System;
using UnityEngine;

public class PlayerLocalView : PlayerView
{
    #region Attributes
    [Header("Sub Views")]
    [SerializeField] private PlayerActView actView;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private CameraBounds cameraBounds;
    #endregion

    #region Properties
    public event Action<Vector2> OnMoved;
    #endregion

    #region Methods
    private void Awake()
    {
        actView.OnUpdatePredictedVisual += HandlePrediction;
        actView.OnMoved += dir => OnMoved?.Invoke(dir);
    }

    public override void ApplyPosition(
        Vector2 pos)
    {
        Vector3 targetPos = new Vector3(pos.x, pos.y, 0);
        transform.position = targetPos;

        FollowCamera(targetPos);
    }

    public void ApplySettings(
        ISettingState settings)
    {
        actView.ApplySettings(settings);
    }

    private void FollowCamera(
        Vector3 playerPos)
    {
        if (mainCamera == null || cameraBounds == null) return;

        float camHeight = mainCamera.orthographicSize;
        float camWidth = camHeight * mainCamera.aspect;

        float minX = cameraBounds.min.x + camWidth;
        float maxX = cameraBounds.max.x - camWidth;
        float minY = cameraBounds.min.y + camHeight;
        float maxY = cameraBounds.max.y - camHeight;

        Vector3 clamped = new Vector3(
            Mathf.Clamp(playerPos.x, minX, maxX),
            Mathf.Clamp(playerPos.y, minY, maxY),
            mainCamera.transform.position.z
        );

        // Immediate stop at boundary
        mainCamera.transform.position = clamped;
    }

    private void HandlePrediction(
        EntityDirection dir,
        EntityAction action)
    {
        SetDirection(dir);
        SetAction(action);
    }
    #endregion
}

