using Core;
using UnityEngine;

namespace Interactables {
    public class MissionComputer : Interactable {
        private FirstPersonCharacterController _playerController;
        private bool _active;
        
        private void Start() {
            _playerController = GameObject.FindWithTag(GameGlobals.PLAYER_TAG).GetComponent<FirstPersonCharacterController>();
            if (_playerController == null) 
                Debug.LogWarning("Player not found");
            
        }
        
        public override void Interact() {
            if (!_active) {
                _active = true;
            } else {
                _active = false;
            }
        }


        public void LoadLevel(string levelName) {
            // Fade to black
            
            // loading transision
            
            // Load Level
        }
    }
}
