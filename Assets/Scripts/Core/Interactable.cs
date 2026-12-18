using UnityEngine;

namespace Core {
    public abstract class Interactable : MonoBehaviour {
        protected SphereCollider Trigger;
        protected Player Player;
        
        private void Start() {
            Trigger = GetComponent<SphereCollider>();
            if (Trigger == null) 
                Debug.LogError($"Trigger not setup in {name}!");
            
        }

        private void OnTriggerEnter(Collider other) {
            if (!other.CompareTag(GameGlobals.PLAYER_TAG))
                return;
            
            Player = other.GetComponent<Player>();
            Player.SetInteractable(this);
        }

        private void OnTriggerExit(Collider other) {
            if (!other.CompareTag(GameGlobals.PLAYER_TAG))
                return;

            Player.ClearInteractable(this);
            Player = null;
        }

        public abstract void Interact();
    }
}
