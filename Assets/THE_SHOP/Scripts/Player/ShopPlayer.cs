using UnityEngine;
using UnityEngine.InputSystem;

namespace TheShop
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ShopPlayer : MonoBehaviour
    {
        [SerializeField] Camera view;
        [SerializeField] ShopScreen screen;
        [SerializeField] ShopSound sound;
        [Range(0.1f, 4f)] public float sensitivity = 1.1f;
        [Range(55, 100)] public float fieldOfView = 72;
        CharacterController body;
        Vector3 velocity;
        Vector3 cameraRest;
        float yaw, pitch, stride, step, lookReady;
        public ShopInteractable Target { get; private set; }

        void Awake()
        {
            body = GetComponent<CharacterController>();
            if (!view) view = GetComponentInChildren<Camera>();
            cameraRest = view.transform.localPosition;
            yaw = transform.eulerAngles.y;
            pitch = Mathf.DeltaAngle(0, view.transform.localEulerAngles.x);
            lookReady = Time.unscaledTime + .45f;
        }

        void Update()
        {
            if (screen && screen.BlocksPlayer) { Target = null; return; }
            if (!Application.isFocused) { Target = null; return; }
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            if (keyboard == null || mouse == null) return;
            if (Cursor.lockState != CursorLockMode.Locked) return;
            Vector2 delta = Time.unscaledTime < lookReady ? Vector2.zero :
                Vector2.ClampMagnitude(mouse.delta.ReadValue(), 100) * (0.075f * sensitivity);
            yaw += delta.x;
            pitch = Mathf.Clamp(pitch - delta.y, -85, 85);
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            view.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
            view.fieldOfView = fieldOfView;
            Vector2 input = new Vector2((keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0),
                (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0));
            input = Vector2.ClampMagnitude(input, 1);
            bool running = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            Vector3 desired = transform.TransformDirection(new Vector3(input.x, 0, input.y)) * (running ? 4.1f : 2.15f);
            velocity = Vector3.MoveTowards(velocity, desired, Time.deltaTime * (input.sqrMagnitude > 0 ? 11 : 15));
            body.Move((velocity + Vector3.down * 3f) * Time.deltaTime);
            float speed = velocity.magnitude;
            if (speed > 0.15f)
            {
                stride += Time.deltaTime * (running ? 12 : 8);
                step += Time.deltaTime * speed;
                if (step > 1.65f) { step = 0; if (sound) sound.Play(ShopSound.Kind.Step, transform.position); }
            }
            else step = 0;
            float amount = Mathf.Clamp01(speed / 2.15f);
            Vector3 bob = new Vector3(Mathf.Sin(stride * .5f) * .014f, Mathf.Sin(stride) * (running ? .032f : .018f), 0) * amount;
            view.transform.localPosition = Vector3.Lerp(view.transform.localPosition, cameraRest + bob, 12 * Time.deltaTime);
            Target = null;
            if (Physics.Raycast(view.transform.position, view.transform.forward, out var hit, 2.65f, ~0, QueryTriggerInteraction.Ignore))
                Target = hit.collider.GetComponentInParent<ShopInteractable>();
            if (Target && !Target.Available) Target = null;
            if (Target && keyboard.eKey.wasPressedThisFrame) Target.Interact();
        }
        void OnApplicationFocus(bool focused)
        {
            if (focused) lookReady = Time.unscaledTime + .5f;
            else { velocity = Vector3.zero; Target = null; }
        }
    }
}
