using System;
using UnityEngine;

namespace Treasure {
    [ExecuteInEditMode]
    public class TreasureChest : Treasure<TreasureChestScriptableObject>
    {
        private bool _isOpen;
        private bool _isAnimating;

        private Transform _lid;
        private Quaternion _closedRotation;

        private float _animationTime;
        
        protected override void Awake() {
            base.Awake();
            
            if (InstantiatedPrefab != null)
                _lid = InstantiatedPrefab.transform.Find("Lid");
            
            if (_lid == null)
                Debug.LogWarning(name + ": Lid not found!");
        }

        private void Update() {
            if (!_isAnimating) return;
            
            _animationTime += Time.deltaTime;

            var normalizedTime = Mathf.Clamp01(_animationTime / 1f);
            var curveValue = treasure.openCurve.Evaluate(normalizedTime);

            var currentAngle = curveValue * treasure.openAngle;
            
            _lid.localRotation = _closedRotation * Quaternion.Euler(0, 0, currentAngle);
            
            if (normalizedTime >= 1f) 
                _isAnimating = false;
        }

        public override void Interact() {
            Player.EarnPoints(treasure.points);
            Player.UpdateChestCounter();
            if (treasure.obtainSound != null) 
                AudioSource.PlayClipAtPoint(treasure.obtainSound, transform.position);
            
            OpenLid();
            NotifyInteracted();

            Player.ClearInteractable(this);
            Destroy(Trigger);
        }

        
        private void OpenLid() {
            if (_isOpen || _lid == null)
                return;
            
            _isOpen = true;
            _isAnimating = true;
            _animationTime = 0f;

            _closedRotation = _lid.rotation;
        }
    }
}