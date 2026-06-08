using Contract.Enum.EntityDomain;
using System.Collections.Generic;
using UnityEngine;

public class VisualPart
{
    public SpriteRenderer Renderer;
    public EntityPartFrame Frame;
    public bool IsItem;

    public bool IsValid
    {
        get { return Renderer != null; }
    }
}

public class VisualView : MonoBehaviour
{
    #region Attributes
    protected readonly List<VisualPart> bodyParts = new();
    protected readonly List<VisualPart> itemParts = new();
    #endregion

    #region Properties
    #endregion

    #region Methods
    public void SetBodyFrame(
        EntityAction action, 
        EntityDirection direction, 
        int frameIndex)
    {
        RenderParts(bodyParts, action, direction, frameIndex);
    }

    public void SetItemFrame(
        EntityAction action,
        EntityDirection direction, 
        int frameIndex)
    {
        RenderParts(itemParts, action, direction, frameIndex);
    }

    public void AddBodyPart(
        SpriteRenderer renderer,
        EntityPartFrame frame)
    {
        bodyParts.Add(new VisualPart { Renderer = renderer, Frame = frame, IsItem = false });
    }

    public void AddItemPart(
        SpriteRenderer renderer, 
        EntityPartFrame frame)
    {
        itemParts.Add(new VisualPart { Renderer = renderer, Frame = frame, IsItem = true });
    }

    public void ClearBodyParts()
    {
        ClearBodySprites();
        bodyParts.Clear();
    }

    public void ClearItemParts()
    {
        ClearItemSprites();
        itemParts.Clear();
    }

    public int GetFramesCountForAction(EntityAction action)
    {
        var reference = bodyParts.Find(p => p.IsValid);
        return reference != null ? reference.Frame.FramesPerAction : 0;
    }
    #endregion

    #region Helper Methods
    private void RenderParts(
        List<VisualPart> parts,
        EntityAction action, 
        EntityDirection direction,
        int frameIndex)
    {
        foreach (var part in parts)
        {
            if (!part.IsValid) continue;

            // Simple modulo safeguard to prevent out of bounds if animations vary in length
            int localizedFrame = frameIndex % part.Frame.FramesPerAction;

            part.Renderer.sprite = part.Frame.GetSprite(action, direction, localizedFrame);
        }
    }

    private void ClearBodySprites()
    {
        foreach (var part in bodyParts)
        {
            if (part.Renderer != null)
                part.Renderer.sprite = null;
        }
    }

    private void ClearItemSprites()
    {
        foreach (var part in itemParts)
        {
            if (part.Renderer != null)
                part.Renderer.sprite = null;
        }
    }
    #endregion
}
