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

        // Only the animated player opts into these controls.
        public bool AdvancedMovement { get; set; }
        bool crouchRequested;
        public bool Crouched { get; private set; }
        public bool Dashing { get; private set; }
        public Vector3 DashDirection { get; private set; }
        public const float DashDuration = .42f;
        const float DashDistance = 4f, DashCooldown = 1.1f, CrouchHeight = 1.48f;
        float normalHeight, dashLeft, nextDash;
        Vector3 normalCenter;

        bool HasHeadroom()
        {
            Vector3 top = normalCenter + Vector3.up * (normalHeight * .5f - body.radius);
            Vector3 low = top - Vector3.up * (normalHeight - CrouchHeight);
            foreach (var hit in Physics.OverlapCapsule(transform.TransformPoint(low),
                transform.TransformPoint(top), body.radius, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore))
            {
                if (!hit.transform.IsChildOf(transform) && !Physics.GetIgnoreLayerCollision(
                    gameObject.layer, hit.gameObject.layer) && !Physics.GetIgnoreCollision(body,hit))
                    return false;
            }
            return true;
        }

        void SetCrouched(bool value)
        {
            if (value == Crouched || (!value && !HasHeadroom())) return;
            Crouched = value;
            if (value)
            {
                body.height = CrouchHeight;
                body.center = normalCenter - Vector3.up * ((normalHeight - CrouchHeight) * .5f);
            }
            else
            {
                body.center = normalCenter;
                body.height = normalHeight;
            }
        }

        void Start()
        {
            body = GetComponent<CharacterController>();
            normalHeight = body.height;
            normalCenter = body.center;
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
            Vector3 direction = transform.right * input.x + transform.forward * input.y;
            bool grounded = body.isGrounded;
            var kb = Keyboard.current;
            bool controls = AdvancedMovement && kb != null && Cursor.lockState == CursorLockMode.Locked;
            bool shift = controls && (kb.leftShiftKey.wasPressedThisFrame || kb.rightShiftKey.wasPressedThisFrame);
            if (AdvancedMovement && dashLeft <= 0f)
            {
                if (controls && (grounded || Crouched) &&
                    (kb.leftCtrlKey.wasPressedThisFrame || kb.rightCtrlKey.wasPressedThisFrame))
                    crouchRequested = !crouchRequested;
                SetCrouched(crouchRequested);
            }
            bool jumping = grounded && !Crouched && dashLeft <= 0f && jump.WasPressedThisFrame();
            if (shift && grounded && !jumping && !Crouched && dashLeft <= 0 && Time.time >= nextDash)
            {
                DashDirection = direction.sqrMagnitude > .001f ? direction.normalized : transform.forward;
                dashLeft = DashDuration;
                nextDash = Time.time + DashCooldown;
            }

            float dt = Time.deltaTime;
            Dashing = dashLeft > 0;
            float slice = Mathf.Min(dt, dashLeft);
            Vector3 deltaMove = direction * (speed * multiplier * (Crouched ? .42f : 1f) * (dt - slice));
            if (Dashing)
            {
                // Integrate the speed curve over this frame so the distance is independent of FPS.
                float u = dashLeft / DashDuration;
                dashLeft = Mathf.Max(0f, dashLeft - slice);
                float v = dashLeft / DashDuration;
                deltaMove += DashDirection * (DashDistance * (u - v) * (.55f + .45f * (u + v)));
            }
            if (grounded) vertical = jumping ? jumpSpeed : -2f;
            vertical += gravity * dt;
            deltaMove.y = vertical * dt;
            var flags = body.Move(deltaMove);
            if ((flags & CollisionFlags.Sides) != 0) dashLeft = 0;
        }

        void OnDisable() => Cursor.lockState = CursorLockMode.None;
    }
}
