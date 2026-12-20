using UnityEngine;

namespace Treasure {
    [CreateAssetMenu(fileName = "newTreasureChest", menuName = "Treasure/Treasure Chest")]
    public class TreasureChestScriptableObject : BaseTreasureScriptableObject {
        [Header("Lid animation")]
        public AnimationCurve openCurve;
        public float openAngle = 90f;
    }
}
