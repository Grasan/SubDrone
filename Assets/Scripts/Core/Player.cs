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
        private InputActionMap _actionMap;  // save if it's the FPS or drone.
        
        // UI
        public GameObject hudCanvas;
        public Text tipText;
        public Text scoreText;
        public Text chestsText;
        private PauseMenu _pauseMenu;
        
        // Chests
        private int chestsInScene;
        private int collectedChests = 0;

        private void Start() {
            _playerInput = GetComponent<PlayerInput>();
            if (_playerInput is null)
                Debug.LogWarning("No Player Input found!");
            if (_playerInput == null) return;
            
            chestsInScene = GameObject.FindGameObjectsWithTag("TreasureChest").Length;
            chestsText.text = $"{chestsInScene} / {collectedChests}";
            
            _controlSchema = _playerInput.currentControlScheme;
            _actionMap = _playerInput.currentActionMap;
        }
        
        public string GetControlSchema() { return _controlSchema; }
        
        public void SetInteractable(Interactable interactable) {
            _interactable = interactable;

            tipText.enabled = _interactable != null;
        }

        public void ClearInteractable(Interactable interactable) {
            if (_interactable == interactable)
                SetInteractable(null);
        }

        public void Interact(InputAction.CallbackContext ctx) {
            if (ctx.phase != InputActionPhase.Performed)
                return;

            if (_interactable is not null) _interactable.Interact();
            else {
                Debug.Log("Nothing to interact with.");
                // Play error sound effect
            }
        }

        #region Gamestate
        public void Pause(InputAction.CallbackContext ctx) {
            if (ctx.phase != InputActionPhase.Performed)
                return;

            _pauseMenu.TogglePause(_controlSchema);
            _playerInput.SwitchCurrentActionMap(_pauseMenu.paused ? GameGlobals.ACTIONMAP_UI_TAG : _actionMap.name);
        }
        /*public void StopGameEmulation(InputAction.CallbackContext ctx) {
            if (ctx.phase != InputActionPhase.Performed)
                return;

            EditorApplication.ExitPlaymode();
        }*/
        #endregion
        

        #region Points
        public void EarnPoints(int points) {
            _points += points;
            scoreText.text = _points.ToString();
        }
        public void SpendPoints(int points) {
            _points -= points;
        }

        public void UpdateChestCounter() {
            collectedChests++;
            chestsText.text = $"{chestsInScene} / {collectedChests}";
        }
        #endregion
        
    }
}
