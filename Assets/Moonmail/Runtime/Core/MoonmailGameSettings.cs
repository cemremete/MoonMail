using UnityEngine;

namespace Moonmail
{
    [CreateAssetMenu(fileName = "MoonmailGameSettings", menuName = "Moonmail/Settings/Game Settings")]
    public sealed class MoonmailGameSettings : ScriptableObject
    {
        [SerializeField] private string projectName = "Moonmail";
        [SerializeField] private string prototypeSceneName = "MoonmailPrototype";
        [SerializeField] private float targetVerticalSliceMinutes = 25f;
        [SerializeField] private bool combatEnabled;
        [SerializeField] private bool craftingEnabled;
        [SerializeField] private bool openWorldEnabled;

        public string ProjectName => projectName;
        public string PrototypeSceneName => prototypeSceneName;
        public float TargetVerticalSliceMinutes => targetVerticalSliceMinutes;
        public bool CombatEnabled => combatEnabled;
        public bool CraftingEnabled => craftingEnabled;
        public bool OpenWorldEnabled => openWorldEnabled;
    }
}
