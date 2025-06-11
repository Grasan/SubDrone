using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core {
    public class Player : MonoBehaviour {
        private Interactable _interactable;
        private int _points = 0;        
        public Canvas HUD;
        public AudioClip interactionError;
        
        public void SetInteractable(Interactable interactable) {
            _interactable = interactable;
        }

        public void Interact(InputAction.CallbackContext ctx) {
            if (ctx.phase != InputActionPhase.Performed)
                return;

            if (_interactable != null) _interactable.Interact();
            else {
                Debug.Log("Nothing to interact with.");
                // Play error sound effect
            }
        }

        public void Pause(InputAction.CallbackContext ctx) {
            if (ctx.phase != InputActionPhase.Performed)
                return;

            Debug.Log("Pause function not yet setup.");
        }
        public void StopGameEmulation(InputAction.CallbackContext ctx) {
            if (ctx.phase != InputActionPhase.Performed)
                return;

            EditorApplication.ExitPlaymode();
        }

        #region Points
        public void EarnPoints(int points) {
            _points += points;
        }
        public void SpendPoints(int points) {
            _points -= points;
        }
        #endregion
        
    }
}
