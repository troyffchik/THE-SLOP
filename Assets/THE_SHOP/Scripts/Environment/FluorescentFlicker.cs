using UnityEngine;

namespace TheShop
{
    [RequireComponent(typeof(Light))]
    public sealed class FluorescentFlicker : MonoBehaviour
    {
        Light lamp;
        float normal, next, remaining;
        void Awake()
        {
            lamp = GetComponent<Light>();
            normal = lamp.intensity;
            next = Time.time + 18;
        }
        void Update()
        {
            if (!lamp.enabled) { lamp.intensity = normal; return; }
            if (Time.time >= next && remaining <= 0) remaining = .22f;
            if (remaining > 0) {
                remaining -= Time.deltaTime;
                lamp.intensity = normal * (Mathf.Sin(remaining * 86) > .3f ? .58f : .91f);
                if (remaining <= 0) { lamp.intensity = normal; next = Time.time + Random.Range(22f, 48f); }
            }
        }
    }
}
