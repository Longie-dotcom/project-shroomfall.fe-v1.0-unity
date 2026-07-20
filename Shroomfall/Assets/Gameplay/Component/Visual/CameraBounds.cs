using UnityEngine;

namespace Assets.Gameplay.Component.Visual
{
    public class CameraBounds : MonoBehaviour
    {
        #region Attributes
        #endregion

        #region Properties
        public Vector2 min;
        public Vector2 max;
        #endregion

        #region Methods
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;

            // Ensure the size is calculated as (Max - Min)
            Vector3 center = (Vector3)((min + max) * 0.5f);
            Vector3 size = (Vector3)(max - min);

            // Use the object's position as the origin for the gizmo
            Gizmos.DrawWireCube(transform.position + center, size);
        }
        #endregion
    }
}
