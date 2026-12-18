using UnityEngine;

namespace Treasure {
    public class TreasurePiece : Treasure<TreasurePieceScriptableObject> {
        
        public override void Interact() {
            Player.EarnPoints(GetPoints());
            if (treasure.obtainSound != null)
                AudioSource.PlayClipAtPoint(treasure.obtainSound, transform.position);
            NotifyInteracted();
            Player.ClearInteractable(this);

            Destroy(gameObject);
        }
    }
}
