using Core;
using UnityEngine;

namespace Interactables {
    public class Radio : Interactable {
        public bool playing;

        public AudioClip interaction;
        public AudioClip song;

        private AudioSource _mAudioSource;

        public override void Interact() {
            if (!playing) return;
            _mAudioSource.Stop();
            _mAudioSource.clip = interaction;
            _mAudioSource.mute = false;
        }
    }
}
