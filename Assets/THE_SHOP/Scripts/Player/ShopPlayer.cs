
using UnityEngine;
using UnityEngine.InputSystem;

namespace TheShop
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ShopPlayer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] Camera view;
        [SerializeField] ShopScreen screen;
        [SerializeField] ShopSound sound;

        [Header("Movement")]
        [Range(0.1f, 4f)]
        public float sensitivity = 1.1f;

        [Range(55, 100)]
        public float fieldOfView = 72;

        [Header("Interaction Hint")]
        [SerializeField] Font hintFont;
        [SerializeField] Color hintColor = Color.white;

        [Range(0.01f, 0.08f)]
        [SerializeField] float keySize = 0.026f;

        [Range(0.01f, 0.08f)]
        [SerializeField] float descriptionSize = 0.022f;

        [Range(0.01f, 0.2f)]
        [SerializeField] float horizontalSpacing = 0.045f;

        [SerializeField] Vector2 hintOffset =
            new Vector2(0.14f, 0.08f);

        [Range(0f, 0.08f)]
        [SerializeField] float surfaceOffset = 0.015f;

        [Header("Hint Animation")]
        [Range(0f, 0.03f)]
        [SerializeField] float bobAmplitude = 0.006f;

        [Range(0.1f, 5f)]
        [SerializeField] float bobSpeed = 1.8f;

        [Range(0.01f, 0.2f)]
        [SerializeField] float followSmoothTime = 0.045f;

        CharacterController body;

        Vector3 velocity;
        Vector3 cameraRest;
        Vector3 hintVelocity;

        float yaw;
        float pitch;
        float stride;
        float step;
        float lookReady;
        float hintTime;

        GameObject interactionHint;
        TextMesh interactionKey;
        TextMesh interactionDescription;

        public ShopInteractable Target { get; private set; }

        void Awake()
        {
            body = GetComponent<CharacterController>();

            if (!view)
                view = GetComponentInChildren<Camera>();

            cameraRest = view.transform.localPosition;

            yaw = transform.eulerAngles.y;

            pitch = Mathf.DeltaAngle(
                0,
                view.transform.localEulerAngles.x
            );

            lookReady = Time.unscaledTime + 0.45f;

            CreateInteractionHint();
        }

        void CreateInteractionHint()
        {
            interactionHint = new GameObject("Interaction Hint");

            interactionKey = new GameObject("Interaction Key")
                .AddComponent<TextMesh>();

            interactionKey.transform.SetParent(
                interactionHint.transform,
                false
            );

            interactionKey.text = "[E]";
            interactionKey.fontSize = 48;
            interactionKey.characterSize = keySize;
            interactionKey.anchor = TextAnchor.MiddleRight;
            interactionKey.alignment = TextAlignment.Right;
            interactionKey.color = hintColor;

            interactionDescription = new GameObject(
                "Interaction Description"
            ).AddComponent<TextMesh>();

            interactionDescription.transform.SetParent(
                interactionHint.transform,
                false
            );

            interactionDescription.fontSize = 42;
            interactionDescription.characterSize = descriptionSize;
            interactionDescription.anchor = TextAnchor.MiddleLeft;
            interactionDescription.alignment = TextAlignment.Left;
            interactionDescription.color = hintColor;

            if (hintFont)
            {
                interactionKey.font = hintFont;
                interactionDescription.font = hintFont;
            }

            interactionKey.transform.localPosition =
                new Vector3(-horizontalSpacing, 0, 0);

            interactionDescription.transform.localPosition =
                new Vector3(horizontalSpacing, 0, 0);

            interactionHint.SetActive(false);
        }

        void Update()
        {
            if (screen && screen.BlocksPlayer)
            {
                Target = null;
                HideHint();
                return;
            }

            if (!Application.isFocused)
            {
                Target = null;
                HideHint();
                return;
            }

            var keyboard = Keyboard.current;
            var mouse = Mouse.current;

            if (keyboard == null || mouse == null)
            {
                Target = null;
                HideHint();
                return;
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                Target = null;
                HideHint();
                return;
            }

            Vector2 delta = Time.unscaledTime < lookReady
                ? Vector2.zero
                : Vector2.ClampMagnitude(
                    mouse.delta.ReadValue(),
                    100
                ) * (0.075f * sensitivity);

            yaw += delta.x;
            pitch = Mathf.Clamp(pitch - delta.y, -85, 85);

            transform.rotation = Quaternion.Euler(0, yaw, 0);

            view.transform.localRotation =
                Quaternion.Euler(pitch, 0, 0);

            view.fieldOfView = fieldOfView;

            Vector2 input = new Vector2(
                (keyboard.dKey.isPressed ? 1 : 0) -
                (keyboard.aKey.isPressed ? 1 : 0),

                (keyboard.wKey.isPressed ? 1 : 0) -
                (keyboard.sKey.isPressed ? 1 : 0)
            );

            input = Vector2.ClampMagnitude(input, 1);

            bool running =
                keyboard.leftShiftKey.isPressed ||
                keyboard.rightShiftKey.isPressed;

            Vector3 desired = transform.TransformDirection(
                new Vector3(input.x, 0, input.y)
            ) * (running ? 4.1f : 2.15f);

            float acceleration =
                input.sqrMagnitude > 0 ? 5.5f : 10f;

            velocity = Vector3.MoveTowards(
                velocity,
                desired,
                acceleration * Time.deltaTime
            );

            body.Move(
                (velocity + Vector3.down * 3f) * Time.deltaTime
            );

            float speed = velocity.magnitude;

            if (speed > 0.15f)
            {
                stride += Time.deltaTime * (running ? 12 : 8);
                step += Time.deltaTime * speed;

                if (step > 1.65f)
                {
                    step = 0;

                    if (sound)
                    {
                        sound.Play(
                            ShopSound.Kind.Step,
                            transform.position
                        );
                    }
                }
            }
            else
            {
                step = 0;
            }

            float amount = Mathf.Clamp01(speed / 2.15f);

            Vector3 bob = new Vector3(
                Mathf.Sin(stride * 0.5f) * 0.014f,
                Mathf.Sin(stride) * (running ? 0.032f : 0.018f),
                0
            ) * amount;

            view.transform.localPosition = Vector3.Lerp(
                view.transform.localPosition,
                cameraRest + bob,
                12 * Time.deltaTime
            );

            Target = null;

            RaycastHit hit;

            if (Physics.SphereCast(
                view.transform.position,
                0.2f,
                view.transform.forward,
                out hit,
                2.65f,
                ~0,
                QueryTriggerInteraction.Ignore))
            {
                Target = hit.collider
                    .GetComponentInParent<ShopInteractable>();
            }

            if (Target && !Target.Available)
                Target = null;

            if (Target)
            {
                UpdateInteractionHint(hit);
            }
            else
            {
                HideHint();
            }

            if (Target && keyboard.eKey.wasPressedThisFrame)
                Target.Interact();
        }

        void UpdateInteractionHint(RaycastHit hit)
        {
            hintTime += Time.deltaTime;

            interactionHint.SetActive(true);

            interactionKey.text = "[E]";
            interactionDescription.text = Target.Prompt;

            Vector3 forward = view.transform.forward;
            Vector3 up = view.transform.up;
            Vector3 right = view.transform.right;

            Vector3 desiredPosition =
                hit.point
                + right * hintOffset.x
                + up * hintOffset.y
                - forward * surfaceOffset;

            Quaternion facing = view.transform.rotation;

            Transform hintTransform = interactionHint.transform;

            hintTransform.position = Vector3.SmoothDamp(
                hintTransform.position,
                desiredPosition,
                ref hintVelocity,
                followSmoothTime
            );

            hintTransform.rotation = Quaternion.Slerp(
                hintTransform.rotation,
                facing,
                15f * Time.deltaTime
            );

            float bob = Mathf.Sin(hintTime * bobSpeed)
                * bobAmplitude;

            interactionKey.transform.localPosition =
                new Vector3(-horizontalSpacing, bob, 0);

            interactionDescription.transform.localPosition =
                new Vector3(horizontalSpacing, bob, 0);
        }

        void HideHint()
        {
            if (interactionHint)
                interactionHint.SetActive(false);

            hintTime = 0;
            hintVelocity = Vector3.zero;
        }

        void OnApplicationFocus(bool focused)
        {
            if (focused)
            {
                lookReady = Time.unscaledTime + 0.5f;
            }
            else
            {
                velocity = Vector3.zero;
                Target = null;
                HideHint();
            }
        }
    }
}
