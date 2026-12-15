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
            _mainCamera = FindAnyObjectByType(typeof(Camera)) as Camera;
            if (_mainCamera == null) Debug.LogError("Radar main camera not found");
            _trigger = GetComponent<SphereCollider>();
            _trigger.radius = radarRadius;
        }

        private void Update() {
            _pingTimer -= Time.deltaTime;
            if (_pingTimer <= 0) {
                PingRadar();
                _pingTimer = PingInterval;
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
                _nearbyTreasure.Remove(treasure);
            }
        }

        private void PingRadar() {
            // Add ping noise here.
            
            var radarPings = new List<TreasurePing>();  // Will be used as soon as I do the UI

            foreach (var treasure in _nearbyTreasure) {
                if (!(Vector3.Distance(transform.position, treasure.transform.position) <= radarRadius)) continue;
                
                var inView = InFieldOfView(treasure);
                var isVisible = CheckVisibility(treasure);  // Check if treasure is hidden behind something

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
            var vpPos = _mainCamera.WorldToViewportPoint(
                treasure.transform.position
            );

            return vpPos is { z: > 0, x: >= 0 and <= 1, y: >= 0 and <= 1 };
        }

        private bool CheckVisibility(TreasureBase treasure) {
            var direction = (treasure.transform.position - transform.position).normalized;
            var distance = Vector3.Distance(transform.position, treasure.transform.position); 
            
            return !Physics.Raycast(transform.position, direction, distance, obstacleMask);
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
