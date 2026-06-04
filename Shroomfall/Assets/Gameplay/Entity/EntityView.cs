using Assets.Data.Enum;
using System;
using UnityEngine;

public abstract class EntityView : MonoBehaviour
{
    #region Attributes
    [SerializeField]
    private EntityVisualView visualView;
    #endregion

    #region Properties
    public Guid ID { get; private set; }
    #endregion

    #region Methods
    public virtual void Initialize(
        Guid id, 
        Vector2 startPosition)
    {
        ID = id;
        transform.position = startPosition;
    }

    public void SetSpeed(
        float moveSpeed)
    {
        visualView.SetSpeed(moveSpeed);
    }

    public void SetDirection(
        Vector2 dir)
    {
        visualView.SetDirection(dir);
    }

    public void SetAction(
        EntityAction action)
    {
        visualView.SetAction(action);
    }

    public virtual void ApplyPosition(
        Vector2 pos)
    {
        Vector3 targetPos = new Vector3(pos.x, pos.y, 0);
        transform.position = targetPos;
    }
    #endregion
}

