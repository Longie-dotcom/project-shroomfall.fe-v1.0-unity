using Contract.Enum.EntityDomain;
using System;
using UnityEngine;

public abstract class EntityView : MonoBehaviour
{
    #region Attributes
    [SerializeField] private EntityVisualView visualView;
    [SerializeField] private EntityAnimationController animationController;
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

    public void SetDirection(
        EntityDirection dir)
    {
        animationController.SetDirection(dir);
    }

    public void SetAction(
        EntityAction action)
    {
        animationController.SetAction(action);
    }

    public virtual void ApplyPosition(
        Vector2 pos)
    {
        Vector3 targetPos = new Vector3(pos.x, pos.y, 0);
        transform.position = targetPos;
    }
    #endregion
}

