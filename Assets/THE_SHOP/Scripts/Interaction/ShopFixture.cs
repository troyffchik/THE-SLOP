using UnityEngine;
namespace TheShop
{
    public sealed class ShopFixture : ShopInteractable
    {
        public enum ActionType { Door, Light, Cooler, Phone, Inspect, Register, ServiceDoor }
        public ActionType action;
        public string description;
        [Range(0, 2)] public int coolerIndex;
        public Transform hinge;
        public Light[] lamps;
        public Renderer indicator;
        public Renderer[] diffusers;
        public Material litMaterial, unlitMaterial;
        public ShiftState shift;
        public ShopScreen screen;
        public ShopSound sound;
        bool on = true, open;
        Quaternion closedRotation;
        Coroutine doorMotion;
        void Awake() { if (hinge) closedRotation = hinge.localRotation; }
        public override string Prompt
        {
            get {
                switch (action) {
                    case ActionType.Door: case ActionType.ServiceDoor: return open ? "Close door" : "Open door";
                    case ActionType.Light: return on ? "Switch light off" : "Switch light on";
                    case ActionType.Cooler: return "Check cooler";
                    case ActionType.Phone: return "Use telephone";
                    case ActionType.Register: return "Open register";
                    default: return "Inspect";
                }
            }
        }
        public override void Interact()
        {
            switch (action)
            {
                case ActionType.Door: case ActionType.ServiceDoor:
                    open = !open;
                    if (hinge) {
                        if (doorMotion != null) StopCoroutine(doorMotion);
                        doorMotion = StartCoroutine(Swing(closedRotation * Quaternion.Euler(0, open ? 95 : 0, 0)));
                    }
                    Play(open ? ShopSound.Kind.DoorOpen : ShopSound.Kind.DoorClose);
                    if (action == ActionType.ServiceDoor && shift) shift.Complete(ShiftTask.ServiceDoor);
                    break;
                case ActionType.Light:
                    on = !on;
                    foreach (var lamp in lamps) if (lamp) lamp.enabled = on;
                    if (indicator) indicator.enabled = on;
                    if (diffusers != null)
                        foreach (var diffuser in diffusers)
                            if (diffuser) diffuser.sharedMaterial = on ? litMaterial : unlitMaterial;
                    Play(ShopSound.Kind.Switch);
                    break;
                case ActionType.Cooler:
                    Play(ShopSound.Kind.Switch);
                    if (shift) shift.CheckCooler(coolerIndex);
                    if (screen) screen.Notice("Cooler temperature stable.  38 F");
                    break;
                case ActionType.Register:
                    Play(ShopSound.Kind.Register);
                    if (shift && shift.RegisterClosed) { if (screen) screen.Notice("Register already sealed."); }
                    else if (screen) screen.OpenRegister();
                    break;
                case ActionType.Phone:
                    Play(ShopSound.Kind.Phone);
                    if (screen) screen.Notice("The line hums. No answer at the office.");
                    break;
                default:
                    Play(ShopSound.Kind.Click);
                    if (screen) screen.Notice(description);
                    break;
            }
        }
        System.Collections.IEnumerator Swing(Quaternion destination)
        {
            Quaternion start = hinge.localRotation;
            for (float t = 0; t < 1; t += Time.deltaTime / .42f) {
                hinge.localRotation = Quaternion.Slerp(start, destination, Mathf.SmoothStep(0, 1, t));
                yield return null;
            }
            hinge.localRotation = destination;
            doorMotion = null;
        }
        void Play(ShopSound.Kind kind) { if (sound) sound.Play(kind, transform.position); }
    }
}
