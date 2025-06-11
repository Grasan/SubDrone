using Core;
using UnityEngine;

namespace SubDrone {
    public class KillField : MonoBehaviour {
        private GameObject _player;

        public Transform resetPosition;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start() {
            _player = GameObject.FindWithTag(GameGlobals.PLAYER_TAG);
        }

        private void OnTriggerEnter(Collider other) {
            if (other.CompareTag(GameGlobals.PLAYER_TAG)) {
                _player.GetComponent<FirstPersonCharacterController>().ResetPlayer(resetPosition);
            }
        }
    }
}
