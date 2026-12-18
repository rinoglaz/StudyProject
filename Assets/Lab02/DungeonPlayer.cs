using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace DungeonLab
{
    [RequireComponent(typeof(CharacterController))]
    public class DungeonPlayer : MonoBehaviour
    {
        public Transform cameraTransform;
        public float speed = 5f, jumpSpeed = 6f, gravity = -20f;
        public float mouseSensitivity = 0.1f, deathY = -15f;
        private CharacterController body;
        private InputAction move, look, jump;
        private float pitch, vertical, multiplier = 1f;
        private bool restarting;

        void Start()
        {
            body = GetComponent<CharacterController>();
            var actions = InputSystem.actions;
            move = actions?.FindAction("Player/Move");
            look = actions?.FindAction("Player/Look");
            jump = actions?.FindAction("Player/Jump");
            if (!cameraTransform || move == null || look == null || jump == null)
            {
                Debug.LogError("Проверь Camera Transform и InputSystem_Actions (Player: Move, Look, Jump).", this);
                enabled = false;
                return;
            }
            move.Enable();
            look.Enable();
            jump.Enable();
            Cursor.lockState = CursorLockMode.Locked;
        }

        public void SetSpeedMultiplier(float value)
        {
            multiplier = value;
            Debug.Log($"Скорость движения: {speed * multiplier} м/с");
        }

        void Update()
        {
            if (restarting) return;
            if (transform.position.y < deathY)
            {
                restarting = true;
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                return;
            }
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                Cursor.lockState = CursorLockMode.None;
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                Cursor.lockState = CursorLockMode.Locked;
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 delta = look.ReadValue<Vector2>() * mouseSensitivity;
                transform.Rotate(0f, delta.x, 0f);
                pitch = Mathf.Clamp(pitch - delta.y, -80f, 80f);
                cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }
            Vector2 input = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
            Vector3 velocity = (transform.right * input.x + transform.forward * input.y) * speed * multiplier;
            if (body.isGrounded)
                vertical = jump.WasPressedThisFrame() ? jumpSpeed : -2f;
            vertical += gravity * Time.deltaTime;
            velocity.y = vertical;
            body.Move(velocity * Time.deltaTime);
        }

        void OnDisable() => Cursor.lockState = CursorLockMode.None;
    }
}
