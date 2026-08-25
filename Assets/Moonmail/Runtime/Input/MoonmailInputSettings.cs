using UnityEngine;
using UnityEngine.InputSystem;

namespace Moonmail
{
    [CreateAssetMenu(fileName = "MoonmailInputSettings", menuName = "Moonmail/Settings/Input Settings")]
    public sealed class MoonmailInputSettings : ScriptableObject
    {
        [SerializeField] private InputActionAsset defaultInputActions;
        [SerializeField] private string playerActionMap = "Player";
        [SerializeField] private string uiActionMap = "UI";
        [SerializeField] private string moveAction = "Move";
        [SerializeField] private string interactAction = "Interact";

        public InputActionAsset DefaultInputActions => defaultInputActions;
        public string PlayerActionMap => playerActionMap;
        public string UiActionMap => uiActionMap;
        public string MoveAction => moveAction;
        public string InteractAction => interactAction;
    }
}
