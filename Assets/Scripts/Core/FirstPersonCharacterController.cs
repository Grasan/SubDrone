using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core {
    public class FirstPersonCharacterController : MonoBehaviour {
        #region Movement Parameters
        [Header("Movement Parameters")]
        [SerializeField] private float maxMovementSpeed;
        private float _gravity;
        [SerializeField] private bool controlsActive = true;
        private bool _isGrounded;
        [SerializeField] private float groundDistance;

        [Header("Rotation Parameters")]
        [Tooltip("The sensitivity over the camera rotation for the mouse")]
        [SerializeField] private float mouseSensitivity;
        [Tooltip("The sensitivity over the camera rotation for a joystick")]
        [SerializeField] private float joystickSensitivity;
        [Tooltip("Note: Rotation downwards (in the camera perspective) are positive")]
        [SerializeField] private float minVerticleAngle;
        [Tooltip("Note: Rotation upwards (in the camera perspective) are negative")]
        [SerializeField] private float maxVerticleAngle;
        [Tooltip("Inverting the rotation in the Y axis")]
        [SerializeField] private bool inverted;
        #endregion

        #region Current Axis
        private Vector2 _movementInputAxis;
        private Vector3 _velocity;
        private Vector2 _rotationInputAxis;
        #endregion

        #region Components
        private CharacterController _characterController;
        public Transform groundCheck;
        public LayerMask groundMask;
        private Camera _mainCamera;
        private Player _player;
        #endregion

        private void Awake() {
            _characterController = GetComponent<CharacterController>();
            if (_characterController == null)
                Debug.LogError("No CharacterController component found");
            
            _mainCamera = GetComponentInChildren<Camera>();
            if (_mainCamera == null)
                Debug.LogError("No MainCamera component found");
            
            _player  = GetComponent<Player>();
            if (_player == null)
                Debug.LogError("No Player component found");
            
            Cursor.lockState = CursorLockMode.Locked;

            LoadPlayerControlValues();

            _movementInputAxis = Vector2.zero;
            _rotationInputAxis = Vector2.zero;
        }

        private void FixedUpdate() {
            Move();
            Look();
        }

        #region Axis Input
        public void SetMovementAxis(InputAction.CallbackContext ctx) {
            _movementInputAxis = ctx.ReadValue<Vector2>();
        }
        public void SetRotationAxis(InputAction.CallbackContext ctx) {
            _rotationInputAxis = ctx.ReadValue<Vector2>();
        }
        #endregion

        #region Movement
        // Player movement and camera rotation
        private void Move() {
            _isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
            if (_isGrounded && _velocity.y < 0)
                _velocity.y = -2f;

            var horizontalMovement = new Vector3(_movementInputAxis.x, 0, _movementInputAxis.y);
            var worldMovement = transform.TransformDirection(horizontalMovement) * maxMovementSpeed;

            // Apply Movement
            _characterController.Move(worldMovement * Time.deltaTime);

            // Gravity
            _velocity.y += _gravity * Time.deltaTime;
            _characterController.Move(_velocity * Time.deltaTime);
        }
        private void Look() {
            var sensitivity = _player.GetControlSchema() == GameGlobals.GAMEPAD_CONTROL_SCHEMA_NAME 
                ? joystickSensitivity 
                : mouseSensitivity;

            // Converting Vector2 values to floating values
            var pitchRotation = _rotationInputAxis.y * sensitivity * Time.deltaTime;
            var yawRotation = _rotationInputAxis.x * sensitivity * Time.deltaTime;

            // Invert Y axis if controll is inverted.
            if (!inverted)
                pitchRotation = -pitchRotation;

            var currentPitch = _mainCamera.transform.localEulerAngles.x;
            if (currentPitch > 180f)
                currentPitch -= 360f;

            // Clamping the pitch rotation to stop the player from overspining in the Y-axis (camera perspective)
            pitchRotation = Mathf.Clamp(currentPitch + pitchRotation, maxVerticleAngle, minVerticleAngle);

            // Applying rotations
            transform.Rotate(Vector3.up * yawRotation);
            _mainCamera.transform.localRotation = Quaternion.Euler(pitchRotation, 0f, 0f);
        }
        #endregion

        #region Reseting
        public void ResetPlayer(Transform resetPosition) {
            _characterController.enabled = false;
            ResetCameraAndPlayerRotation(resetPosition);
            ResetPlayerVelocityAndPosition(resetPosition);            
            _characterController.enabled = true;
        }
        private void ResetCameraAndPlayerRotation(Transform resetPosition) {
            _mainCamera.transform.eulerAngles = new Vector3(resetPosition.rotation.x, 0f, 0f);
            transform.eulerAngles = new Vector3(0f, resetPosition.rotation.y, 0f);
        }
        private void ResetPlayerVelocityAndPosition(Transform resetPosition) {
            _velocity = Vector3.zero;
            transform.position = resetPosition.position;
        }
        #endregion

        public void SetControlsActive(bool value) { controlsActive = value; }

        private void LoadPlayerControlValues() {
            mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 10f);
            joystickSensitivity = PlayerPrefs.GetFloat("JoystickSensitivity", 100f);
            inverted = Boolean.Parse(PlayerPrefs.GetString("FirstPersonInverted", "false"));
        }
    }
}