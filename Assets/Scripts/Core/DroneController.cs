using UnityEngine;
using UnityEngine.InputSystem;

namespace Core {
    public class DroneController : MonoBehaviour {
        #region Stats
        [Header("Stats")]
        [Tooltip("It's health... basicaly health.")]
        [SerializeField] private float droneIntegrity = 1.0f;
        #endregion
        #region Movement Parameters
        [Header("Speed Parameters")]
        [SerializeField] private float thrustAcceleration;
        [SerializeField] private float thrustDeceleration;
        [SerializeField] private float maxForwardSpeed;
        [SerializeField] private float maxElevationSpeed;
        [Header("Rotation Parameters")]
        [SerializeField] private float rotationAcceleration;
        [SerializeField] private float rotationDeceleration;
        [SerializeField] private float maxRotationSpeed;
        [Tooltip("Inverting the rotation in the Y axis")]
        [SerializeField] private bool inverted = true;
        [Space]
        #endregion
        
        // Constants
        private float COLLISION_MULTIPLIER = 0.25f;
        
        // Current speeds
        private Vector3 _currentVelocity;
        private Vector3 _currentAngularRotation;
        
        // Axis
        private float _forwardAxis;
        private float _elevationAxis;
        private Vector2 _rotationAxis;
        private float _rollAxis;
        
        // Components
        private BoxCollider _col;
        private Rigidbody _rb;

        private void Awake() {
            //Component Setup
            _col = GetComponent<BoxCollider>();
            if (_col == null) 
                Debug.LogError("Could not find the player's BoxCollider Component!");
            
            _rb = GetComponent<Rigidbody>();
            if (_rb == null)
                Debug.LogError("Could not find the player's RigidBody Component!");
            
            LoadPlayerControlValues();

            // Velocity Reset
            _currentVelocity = Vector3.zero;
            _currentAngularRotation = Vector3.zero;
        }

        private void FixedUpdate() {
            Move();
            Rotate();
        }

        #region Axis Input
        public void AccelerateForward(InputAction.CallbackContext ctx) {
            _forwardAxis = ctx.ReadValue<float>();
        }
        public void AccelerateElevation(InputAction.CallbackContext ctx) {
            _elevationAxis = ctx.ReadValue<float>();
        }
        public void Rotation(InputAction.CallbackContext ctx) {
            Vector2 input = ctx.ReadValue<Vector2>();
            _rotationAxis = inverted ? new Vector2(input.x, -input.y) : input;
        }
        #endregion
        
        #region Movement
        public void Roll(InputAction.CallbackContext ctx) {
            _rollAxis = ctx.ReadValue<float>();
        }
        private void Move() { 
            var targetSpeed = new Vector3(0, _elevationAxis * maxElevationSpeed, _forwardAxis * maxForwardSpeed);
            
            _currentVelocity = Vector3.MoveTowards(
                _currentVelocity,
                targetSpeed.magnitude > 0.1f 
                    ? targetSpeed 
                    : Vector3.zero,
                (targetSpeed.magnitude > 0.1f 
                    ? rotationAcceleration 
                    : rotationDeceleration) * Time.fixedDeltaTime
            );

            var movement = transform.TransformDirection(_currentVelocity) * Time.fixedDeltaTime;

            if (Physics.Raycast(_rb.position, movement.normalized, out RaycastHit hit, movement.magnitude)) {
                var collisionDamage = COLLISION_MULTIPLIER * CalcCollisionDamage();
                Debug.Log($"Collision detected with: {hit.collider.name}");
                TakeDamage(collisionDamage);
                Debug.Log($"damage: {collisionDamage}");
                _currentVelocity = Vector3.zero;
            } else {
                // Applying movement.
                _rb.MovePosition(_rb.position + movement);
            }
        }
        private void Rotate() {
            var targetAngularVelocity = new Vector3(
                -_rotationAxis.y * maxRotationSpeed,
                _rotationAxis.x * maxRotationSpeed,
                _rollAxis * maxRotationSpeed
            );

            _currentAngularRotation = Vector3.MoveTowards(
                _currentAngularRotation,
                (new Vector3(_rotationAxis.y, _rotationAxis.x, _rollAxis).magnitude > 0.1f
                    ? targetAngularVelocity
                    : Vector3.zero),
                (new Vector3(_rotationAxis.y, _rotationAxis.x, _rollAxis).magnitude > 0.1f
                    ? rotationAcceleration
                    : rotationDeceleration) * Time.fixedDeltaTime
            );
            
            // Applying rotation.
            var deltaRotation = Quaternion.Euler(_currentAngularRotation * Time.fixedDeltaTime);
            _rb.MoveRotation(_rb.rotation * deltaRotation);
        }
        #endregion

        #region Health Related  //ToDo: create functionality that dammages the dorne depending on speed.
        public void TakeDamage(float damage) {
            droneIntegrity -= damage;
            CheckIntegrity();
        }
        private float CalcCollisionDamage() {
            var speedPercentage = _currentVelocity.z / maxForwardSpeed;

            return speedPercentage * COLLISION_MULTIPLIER;
        }
        private void CheckIntegrity() {
            if (droneIntegrity <= 0) {
                Debug.Log("Drone is destroyed!");
            }
        }
        #endregion

        private void LoadPlayerControlValues() {
            inverted = bool.Parse(PlayerPrefs.GetString("DroneInverted", "true"));
        }
    }
}
