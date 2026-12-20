using UnityEngine;

namespace Treasure {
    [ExecuteInEditMode]
    public abstract class Treasure<T> : TreasureBase where T : BaseTreasureScriptableObject {
        [ExecuteInEditMode]
        public T treasure;
        [SerializeField, HideInInspector] private GameObject _instantiatedPrefab;
        protected GameObject InstantiatedPrefab => _instantiatedPrefab;

        #if UNITY_EDITOR
        private T _previusTreasure;
        #endif

        protected virtual void Awake() {
            SetupTreasure();
        }

        #if UNITY_EDITOR
        protected void OnValidate() {
            UnityEditor.EditorApplication.delayCall += () => {
                if (this == null || _previusTreasure == treasure) return;
                
                SetupTreasure();
                _previusTreasure = treasure;
            };
        }
        #endif

        private void SetupTreasure() {
            var prefab = treasure != null ? treasure.prefab : null;
            var instanceName = prefab != null ? prefab.name + "(Clone)" : null;

            if (_instantiatedPrefab != null && _instantiatedPrefab.name != instanceName) {
                DestroyPrefab(_instantiatedPrefab);
                _instantiatedPrefab = null;
            }

            if (prefab == null) return;

            for (var i = transform.childCount - 1; i >= 0; i--) {
                var child = transform.GetChild(i).gameObject;
                if (child.name != instanceName || child == _instantiatedPrefab) continue;

                if (_instantiatedPrefab == null) _instantiatedPrefab = child;
                else DestroyPrefab(child);
            }

            if (_instantiatedPrefab != null) return;

            _instantiatedPrefab = Instantiate(prefab, transform);
            _instantiatedPrefab.transform.localPosition = Vector3.zero;
            _instantiatedPrefab.transform.localRotation = Quaternion.identity;
            _instantiatedPrefab.transform.localScale = Vector3.one;
        }

        private void DestroyPrefab(GameObject prefab) {
            if (Application.isPlaying) Destroy(prefab);
            else DestroyImmediate(prefab);
        }

        public override int GetPoints() {
            return treasure.points;
        }
    }
}