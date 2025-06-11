using Core;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Interactables {
    public class MissionComputer : Interactable {
        private FirstPersonCharacterController _playerController;
        private bool _active;
        
        public GameObject missionSelectionCanvas;

        private void Start() {
            missionSelectionCanvas.SetActive(false);
            //missionSelectionCanvas = GameObject.Find("MissionSelect_GUI");
            
            _playerController = GameObject.Find(GameGlobals.PLAYER_TAG).GetComponent<FirstPersonCharacterController>();
            if (_playerController == null) 
                Debug.LogWarning("Player not found");
        }
        
        public override void Interact() {
            if (!_active) {
                _active = true;
                missionSelectionCanvas.SetActive(true);

                // Dissable Movement in game-world
                _playerController.SetControlsActive(false);

                // show cursor
                Cursor.visible = true;

                Debug.Log("Player interacted with the mission-control computer.");
            } else {
                _active = false;
                missionSelectionCanvas.SetActive(false);
                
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
