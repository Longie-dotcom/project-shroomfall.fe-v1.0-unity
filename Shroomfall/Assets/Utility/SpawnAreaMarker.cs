using Contract.Enum.WorldDomain;
using UnityEngine;

namespace Assets.Utility
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class SpawnAreaMarker : MonoBehaviour
    {
        #region Attributes
        #endregion

        #region Properties
        public string EntityID;
        public SpawnRuleType RuleType;
        public int MinCount = 1;
        public int MaxCount = 1;
        public float Weight = 1;
        #endregion

        #region Methods
        #endregion
    }
}