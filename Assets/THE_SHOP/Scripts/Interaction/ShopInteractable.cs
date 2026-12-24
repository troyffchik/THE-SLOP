using UnityEngine;

namespace TheShop
{
    public abstract class ShopInteractable : MonoBehaviour
    {
        public abstract string Prompt { get; }
        public virtual bool Available => isActiveAndEnabled;
        public abstract void Interact();
    }
}
