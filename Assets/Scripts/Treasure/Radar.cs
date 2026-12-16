using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Treasure {
    public class Radar : MonoBehaviour {

        [Header("Radar settings")]
        [SerializeField] private float radarRadius = 10f;
        [SerializeField] private const float PingInterval = 3f;
        private float _pingTimer = PingInterval;
        public LayerMask obstacleMask;

        private readonly List<TreasureBase> _nearbyTreasure = new();     // Within trigger volume
        
        private Camera _mainCamera;

        public Text pingTimerTxt;
        public Text nearbyCounterTxt;
        public Text inViewCounterTxt;
        public Text visibleCounterTxt;
        private SphereCollider _trigger;

        private void Start() {
            _mainCamera = GetComponent<Camera>();
            if (_mainCamera == null) Debug.LogError("Radar main camera not found");
            _trigger = GetComponent<SphereCollider>();
            _trigger.radius = radarRadius;
        }

        private void OnEnable() {
            TreasureBase.TreasureInteracted += RemoveTreasure;
        }

        private void OnDisable() {
            TreasureBase.TreasureInteracted -= RemoveTreasure;
        }

        private void Update() {
            _pingTimer -= Time.deltaTime;
            if (_pingTimer <= 0) {
                _pingTimer = PingInterval;
                PingRadar();
            }
            pingTimerTxt.text = _pingTimer.ToString("F0");
        }

        private void OnTriggerEnter(Collider other) {
            if (other.TryGetComponent<TreasureBase>(out var treasure)) {
                _nearbyTreasure.Add(treasure);
            }
        }

        private void OnTriggerExit(Collider other) {
            if (other.TryGetComponent<TreasureBase>(out var treasure)) {
                RemoveTreasure(treasure);
            }
        }

        private void RemoveTreasure(TreasureBase treasure) {
            _nearbyTreasure.RemoveAll(nearbyTreasure => nearbyTreasure == treasure);
        }

        private void PingRadar() {
            // Add ping noise here.
            
            var radarPings = new List<TreasurePing>();  // Will be used as soon as I do the UI

            _nearbyTreasure.RemoveAll(treasure => treasure == null);

            foreach (var treasure in _nearbyTreasure) {
                if (!(Vector3.Distance(transform.position, treasure.transform.position) <= radarRadius)) continue;
                
                var inView = InFieldOfView(treasure);
                var isVisible = inView && IsVisible(treasure);

                var state = RadarState.Nearby;
                
                if (isVisible) {
                    state = RadarState.Visible;
                } else if (inView) {
                    state = RadarState.InView;
                }
                
                radarPings.Add(new TreasurePing(treasure, state));
            }

            // UI functionality here.
            UpdateUI(radarPings);
        }

        private bool InFieldOfView(TreasureBase treasure) {
            if (_mainCamera == null || treasure == null) return false;

            var viewportPosition = _mainCamera.WorldToViewportPoint(treasure.transform.position);
            return viewportPosition.z >= _mainCamera.nearClipPlane &&
                   viewportPosition.z <= _mainCamera.farClipPlane &&
                   viewportPosition.x >= 0f && viewportPosition.x <= 1f &&
                   viewportPosition.y >= 0f && viewportPosition.y <= 1f;
        }

        private bool IsVisible(TreasureBase treasure) {
            if (_mainCamera == null || treasure == null) return false;

            var rayOrigin = _mainCamera.transform.position;
            var rayDirection = treasure.transform.position - rayOrigin;
            var distance = rayDirection.magnitude;
            if (distance <= Mathf.Epsilon) return true;

            var layerMask = obstacleMask.value == 0 ? Physics.DefaultRaycastLayers : obstacleMask.value;
            foreach (var hit in Physics.RaycastAll(rayOrigin, rayDirection / distance, distance, layerMask,
                         QueryTriggerInteraction.Ignore)) {
                var hitTransform = hit.collider.transform;
                var isCameraRig = hitTransform == _mainCamera.transform ||
                                  hitTransform.IsChildOf(_mainCamera.transform) ||
                                  _mainCamera.transform.IsChildOf(hitTransform);
                var isTreasure = hitTransform == treasure.transform || hitTransform.IsChildOf(treasure.transform);

                if (!isCameraRig && !isTreasure) return false;
            }

            return true;
        }

        private void UpdateUI(List<TreasurePing> treasurePings) {
            int nearby = 0, inView = 0,  visible = 0;
            
            foreach (var ping in treasurePings) {
                switch (ping.radarState) {
                    case RadarState.Nearby:
                        nearby++;
                        break;
                    case RadarState.InView:
                        inView++;
                        break;
                    case RadarState.Visible:
                        visible++;
                        break;

                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            
            // UI here
            nearbyCounterTxt.text = $"{nearby}";
            inViewCounterTxt.text = $"{inView}";
            visibleCounterTxt.text = $"{visible}";
        }
    }
    
    public class TreasurePing {
        //TODO: add functionality later for handling positioning and adding elements to an radar UI. 
        
        public readonly TreasureBase Treasure;
        public readonly RadarState radarState;
        
        public TreasurePing(TreasureBase treasure, RadarState state) {
            Treasure = treasure;
            radarState = state;
        }
    }
    
    public enum RadarState {
        Nearby,
        InView,
        Visible
    }
}
