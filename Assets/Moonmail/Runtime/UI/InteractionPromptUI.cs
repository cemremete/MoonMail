using TMPro;
using UnityEngine;

namespace Moonmail
{
    public sealed class InteractionPromptUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TextMeshProUGUI promptText;

        public bool IsVisible => canvasGroup != null && canvasGroup.alpha > 0.01f;
        public string CurrentPrompt => promptText != null ? promptText.text : string.Empty;

        private void Reset()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            promptText = GetComponentInChildren<TextMeshProUGUI>();
        }

        private void Awake()
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            if (promptText == null)
            {
                promptText = GetComponentInChildren<TextMeshProUGUI>();
            }

            Hide();
        }

        public void Show(string prompt)
        {
            if (promptText != null)
            {
                promptText.text = prompt;
            }

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }
        }

        public void Hide()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }
        }
    }
}
