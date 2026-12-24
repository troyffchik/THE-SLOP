using System;
using UnityEngine;
using UnityEngine.Events;

namespace TheShop
{
    public enum ShiftTask { Register, Coolers, ServiceDoor }

    public sealed class ShiftState : MonoBehaviour
    {
        [SerializeField] UnityEvent onStoryReady;
        public event Action Changed;
        public event Action StoryReady;
        public bool RegisterClosed { get; private set; }
        public bool CoolersChecked { get; private set; }
        public bool DoorChecked { get; private set; }
        public bool IsStoryReady { get; private set; }
        int coolerMask;
        public int CoolersVisited => ((coolerMask & 1) != 0 ? 1 : 0) +
            ((coolerMask & 2) != 0 ? 1 : 0) + ((coolerMask & 4) != 0 ? 1 : 0);
        public void CheckCooler(int index)
        {
            if (index < 0 || index > 2) return;
            coolerMask |= 1 << index;
            if (coolerMask == 7) Complete(ShiftTask.Coolers);
            else Changed?.Invoke();
        }
        public bool IsDone(ShiftTask task) => task == ShiftTask.Register ? RegisterClosed :
            task == ShiftTask.Coolers ? CoolersChecked : DoorChecked;

        public void Complete(ShiftTask task)
        {
            if (IsDone(task)) return;
            switch (task)
            {
                case ShiftTask.Register: RegisterClosed = true; break;
                case ShiftTask.Coolers: CoolersChecked = true; break;
                case ShiftTask.ServiceDoor: DoorChecked = true; break;
            }
            if (!IsStoryReady && RegisterClosed && CoolersChecked && DoorChecked)
            {
                IsStoryReady = true;
                onStoryReady?.Invoke();
                StoryReady?.Invoke();
            }
            Changed?.Invoke();
        }
    }
}
