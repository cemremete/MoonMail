using UnityEngine;

namespace Moonmail
{
    [CreateAssetMenu(fileName = "MoonmailVisualSettings", menuName = "Moonmail/Settings/Visual Settings")]
    public sealed class MoonmailVisualSettings : ScriptableObject
    {
        [SerializeField] private Color dayAmbientColor = new(1f, 0.86f, 0.63f);
        [SerializeField] private Color nightAmbientColor = new(0.18f, 0.43f, 0.55f);
        [SerializeField] private Color nightFogColor = new(0.33f, 0.22f, 0.47f);
        [SerializeField] private Color lanternColor = new(1f, 0.72f, 0.29f);
        [SerializeField] private float dayLightIntensity = 1.05f;
        [SerializeField] private float nightLightIntensity = 0.22f;

        public Color DayAmbientColor => dayAmbientColor;
        public Color NightAmbientColor => nightAmbientColor;
        public Color NightFogColor => nightFogColor;
        public Color LanternColor => lanternColor;
        public float DayLightIntensity => dayLightIntensity;
        public float NightLightIntensity => nightLightIntensity;
    }
}
