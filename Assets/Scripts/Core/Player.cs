using UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Core {
    public class Player : MonoBehaviour {
        private Interactable _interactable;
        private int _points = 0;        
        public AudioClip interactionError;
        
        // Controls
        private PlayerInput _playerInput;
        private string _controlSchema;
        
        // UI
        public GameObject hudCanvas;
        private Text _tipText;
        private PauseMenu _pauseMenu;

        private void Start() {
            hudCanvas = GameObject.Find("HUD");
            if (hudCanvas == null)
                Debug.LogWarning("No HUD found!");
            
            _playerInput = GetComponent<PlayerInput>();
            if (_playerInput == null)
                Debug.LogWarning("No Player Input found!");
            _controlSchema = _playerInput.currentControlScheme;
            
            _tipText = GameObject.Find("Tip_TXT").GetComponent<Text>();
            if (_tipText == null) 
                Debug.LogWarning("_tipText could not be found!");

            _pauseMenu = FindFirstObjectByType<PauseMenu>();
            if (_pauseMenu == null)
                Debug.LogWarning("_pauseMenu not found!");
            
            _tipText.text = string.Empty;
            hudCanvas.SetActive(false);
        }
        
        public string GetControlSchema() { return _controlSchema; }
        
        public void SetInteractable(Interactable interactable) {
            _interactable = interactable;

            if (_interactable != null) {
                hudCanvas.SetActive(true);
                _tipText.text = _interactable.interactionTip;
            } else {
                hudCanvas.SetActive(false);
                _tipText.text = "";
            }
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

            _pauseMenu.TogglePause(_controlSchema);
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
