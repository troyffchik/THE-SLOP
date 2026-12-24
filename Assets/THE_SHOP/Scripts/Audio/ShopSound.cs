using UnityEngine;
namespace TheShop
{
    public sealed class ShopSound : MonoBehaviour
    {
        public enum Kind { Step, Door, Switch, Register, Phone, Click }
        public AudioClip[] clips;
        public AudioClip roomTone, streetTone;
        void Awake()
        {
            Loop(roomTone, .18f);
        }
        void Loop(AudioClip clip, float volume)
        {
            if (!clip) return;
            var source = gameObject.AddComponent<AudioSource>();
            source.clip = clip; source.loop = true; source.volume = volume;
            source.spatialBlend = 0; source.Play();
        }
        public void Play(Kind kind, Vector3 position)
        {
            int index = (int)kind;
            if (clips == null || index >= clips.Length || !clips[index]) return;
            AudioSource.PlayClipAtPoint(clips[index], position, kind == Kind.Step ? .32f : .52f);
        }
    }
}
