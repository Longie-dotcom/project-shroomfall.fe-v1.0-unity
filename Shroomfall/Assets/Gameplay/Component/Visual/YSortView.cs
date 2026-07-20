using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Gameplay.Component.Visual
{
    [ExecuteAlways]
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(SortingGroup))]
    public class YSortView : MonoBehaviour
    {
        #region Attributes

        private SortingGroup group;
        private SpriteRenderer spriteRenderer;
        private const int SORT_MULTIPLIER = 2;

        #endregion

        #region Unity Lifecycle

        private void OnEnable()
        {
            group = GetComponent<SortingGroup>();
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void LateUpdate()
        {
            if (group == null || spriteRenderer == null)
                return;

            // Grab the absolute bottom edge of the sprite's current visual boundary
            float bottomY = spriteRenderer.bounds.min.y;

            group.sortingOrder = Mathf.RoundToInt(-bottomY * SORT_MULTIPLIER);
        }

        #endregion
    }
}