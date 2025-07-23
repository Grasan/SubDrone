using Core;
using UnityEngine;

namespace Interactables {
    public class MissionComputer : Interactable {
        private FirstPersonCharacterController _playerController;
        private bool _active;
        
        private GameObject _missionSelectionCanvas;

        private void Start() {
            _missionSelectionCanvas = GameObject.Find("MissionMenu");
            if (_missionSelectionCanvas == null)
                Debug.LogWarning("MissionSelect_GUI could not be found");
            
            _playerController = GameObject.FindWithTag(GameGlobals.PLAYER_TAG).GetComponent<FirstPersonCharacterController>();
            if (_playerController == null) 
                Debug.LogWarning("Player not found");
            
            _missionSelectionCanvas.SetActive(false);
        }
        
        public override void Interact() {
            if (!_active) {
                _active = true;
                _missionSelectionCanvas.SetActive(true);

                // Dissable Movement in game-world
                _playerController.SetControlsActive(false);
                
                // show cursor
                Cursor.visible = true;

                Debug.Log("Player interacted with the mission-control computer.");
            } else {
                _active = false;
                _missionSelectionCanvas.SetActive(false);
                
                // Enable Movement in game-world
                _playerController.SetControlsActive(true);
                
                // Hide cursor
                Cursor.visible = false;
            }
            
        }

        public void LoadLevel(string levelName) {
            // Fade to black
            
            // loading transision
            
            // Load Level
        }

        public void LoadLevelInfo() {
            
        }
    }
}
