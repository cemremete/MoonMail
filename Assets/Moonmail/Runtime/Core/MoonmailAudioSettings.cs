using UnityEngine;

namespace Moonmail
{
    [CreateAssetMenu(fileName = "MoonmailAudioSettings", menuName = "Moonmail/Settings/Audio Settings")]
    public sealed class MoonmailAudioSettings : ScriptableObject
    {
        [Range(0f, 1f)]
        [SerializeField] private float masterVolume = 0.8f;

        [Range(0f, 1f)]
        [SerializeField] private float musicVolume = 0.65f;

        [Range(0f, 1f)]
        [SerializeField] private float ambienceVolume = 0.75f;

        [Range(0f, 1f)]
        [SerializeField] private float sfxVolume = 0.8f;

        public float MasterVolume => masterVolume;
        public float MusicVolume => musicVolume;
        public float AmbienceVolume => ambienceVolume;
        public float SfxVolume => sfxVolume;
    }
}
