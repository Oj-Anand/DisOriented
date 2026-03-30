using UnityEngine;
using TMPro;
using DG.Tweening;
using DisOriented.Narrative.Core;
using UnityEngine.InputSystem;

namespace DisOriented.Narrative
{
    /// <summary>
    /// Brief narration text from a dark overlay 
    /// </summary>
    public class TransitionNaration : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private TextMeshProUGUI narrationText;
        [SerializeField] private CanvasGroup canvasGroup;

        private bool _waitingForTap;

        private void Awake() => panel.SetActive(false);

        private void OnEnable()
        {
            var dm = DialogueManager.Instance;
            if (dm != null)
            {
                dm.OnLinePresented += HandleLine;
                dm.OnConversationEnded += HandleEnded;
            }
        }

        private void OnDisable()
        {
            var dm = DialogueManager.Instance;
            if (dm != null)
            {
                dm.OnLinePresented -= HandleLine;
                dm.OnConversationEnded -= HandleEnded;
            }
        }

        private void Update()
        {
            if (_waitingForTap &&(Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame))
            {
                _waitingForTap = false;
                DialogueManager.Instance?.AdvanceToNext();
            }
        }

        private void HandleLine(DialogueLineEvent e)
        {
            if (e.NodeType != "transition") return;
            panel.SetActive(true);
            narrationText.text = e.Text;
            canvasGroup.alpha = 0f;
            canvasGroup.DOFade(1f, 0.6f).SetUpdate(true).OnComplete(() => _waitingForTap = true);
        }

        private void HandleEnded(DialogueEndedEvent e)
        {
            if (panel.activeSelf)
                canvasGroup.DOFade(0f, 0.4f).SetUpdate(true).OnComplete(() => panel.SetActive(false));
        }

    }
}

