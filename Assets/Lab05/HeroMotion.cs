using UnityEngine;
using UnityEngine.InputSystem;

namespace LabFive
{
    public class HeroMotion : MonoBehaviour
    {
        public Animator hero;
        public DungeonLab.DungeonPlayer motor;
        public Camera view;
        public Transform pivot;
        CharacterController body;
        Renderer[] renderers;
        bool firstPerson, rising;

        string special;
        Vector3 standingPivot;
        bool installed;

        void Start()
        {
            body = GetComponent<CharacterController>();
            standingPivot = pivot.localPosition;
            installed = hero.HasState(0, Animator.StringToHash("Base Layer.Dash")) &&
                hero.HasState(0, Animator.StringToHash("Base Layer.Crouch")) &&
                hero.HasState(0, Animator.StringToHash("Base Layer.CrouchWalk"));
            motor.AdvancedMovement = installed;
            if (!installed) Debug.LogWarning("Run Tools > Lab 05 > Build to install Dash and Crouch.");
            renderers = hero.GetComponentsInChildren<Renderer>(true);
            hero.applyRootMotion = false;
            hero.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }

        void LateUpdate()
        {
            if (!motor.enabled || Time.timeScale == 0) return;
            var kb = Keyboard.current;
            if (kb != null && kb.vKey.wasPressedThisFrame) firstPerson = !firstPerson;
            Vector3 flat = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
            float speed = flat.magnitude;
            hero.SetFloat("Speed",speed < .1f ? 0 : speed);
            string target = motor.Dashing ? "Dash" : motor.Crouched ?
                (speed > .1f ? "CrouchWalk" : "Crouch") : null;
            bool up = !body.isGrounded && body.velocity.y > 1f;
            bool changed = special != target;
            if (changed)
            {
                special = target;
                string state = target ?? (up ? "Jump" : speed > .1f ? "Run" : "Idle");
                hero.CrossFadeInFixedTime("Base Layer." + state, motor.Dashing ? .045f : .105f, 0, 0f);
            }
            pivot.localPosition = Vector3.MoveTowards(pivot.localPosition,
                standingPivot - Vector3.up * (motor.Crouched ? .5f : 0f), 4f * Time.deltaTime);
            bool ready = !changed && special == null && !hero.IsInTransition(0) && (hero.GetCurrentAnimatorStateInfo(0).IsName("Idle") ||
                hero.GetCurrentAnimatorStateInfo(0).IsName("Run"));
            bool dancing = hero.IsInTransition(0) ? hero.GetNextAnimatorStateInfo(0).IsName("Dance")
                : hero.GetCurrentAnimatorStateInfo(0).IsName("Dance");
            dancing &= special == null && !changed;
            if (up && !rising && (ready || dancing)) hero.SetTrigger("Jump");
            rising = up;
            if (ready && body.isGrounded && Cursor.lockState == CursorLockMode.Locked &&
                QuestUI.ResumeFrame != Time.frameCount && !(kb != null && kb.escapeKey.wasPressedThisFrame))
            {
                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) hero.SetTrigger("Punch");
                else if (kb != null && kb.fKey.wasPressedThisFrame && speed < .1f) hero.SetTrigger("Dance");
                else if (kb != null && kb.gKey.wasPressedThisFrame) hero.SetTrigger("Wave");
            }
            Quaternion facing = speed > .15f ? Quaternion.LookRotation(flat) : transform.rotation;
            if (motor.Dashing) facing = Quaternion.LookRotation(motor.DashDirection);
            if (dancing) facing = transform.rotation * Quaternion.Euler(0,180,0);
            hero.transform.rotation = Quaternion.RotateTowards(hero.transform.rotation,facing,(motor.Dashing ? 2400f : 720f)*Time.deltaTime);

            Vector3 offset = -pivot.forward * 2.6f + pivot.up * .32f;
            float dist = firstPerson && !dancing ? 0 : offset.magnitude;
            if (dist > 0 && Physics.SphereCast(pivot.position,.14f,offset.normalized,out var hit,dist,
                    Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
                dist = Mathf.Max(0,hit.distance-.08f);
            view.transform.SetPositionAndRotation(pivot.position+offset.normalized*dist,
                pivot.rotation * Quaternion.Euler(13f * Mathf.Clamp01(dist/2.6f),0,0));
            foreach (var r in renderers) r.enabled = dist > .6f;
        }
    }
}
