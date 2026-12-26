using UnityEngine;
namespace TheShop
{
    public sealed class ShopSound : MonoBehaviour
    {
        public enum Kind { Step, Switch, Register, Phone, Click, DoorOpen, DoorClose }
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

    GameObject audioObject = new GameObject("OneShot Sound");
    audioObject.transform.position = position;

    AudioSource source = audioObject.AddComponent<AudioSource>();
    source.clip = clips[index];
    source.volume = kind == Kind.Step ? .32f : .52f;
    source.pitch = kind == Kind.Step
        ? Random.Range(0.94f, 1.06f)
        : 1f;

    source.spatialBlend = 0;
    source.Play();

    Destroy(audioObject, clips[index].length / source.pitch);
}
    }
}
