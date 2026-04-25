using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DisOriented.Minigames.JargonJam
{
    public class JargonJamUI : MonoBehaviour
    {
        [Header("Text Elements")]
        [SerializeField] private TextMeshProUGUI targetSentenceText;
        [SerializeField] private TextMeshProUGUI typedSentenceText;

        [Header("Indicators")]
        [SerializeField] private Image timerBarFill; 
        [SerializeField] private Image[] typoSlots;

        [Header("Colors")]
        [SerializeField] private Color normalTextColor = Color.white;
        [SerializeField] private Color typoColor = Color.red;
        [SerializeField] private Color activeSlotColor = Color.green;
        [SerializeField] private Color usedSlotColor = Color.red; 

        public void Initialize()
        {
            typedSentenceText.color = normalTextColor;
            typedSentenceText.text = "";
        }

        public void SetTargetSentence(string sentence)
        {
            targetSentenceText.text = sentence;
            typedSentenceText.text = "";
            typedSentenceText.color = normalTextColor;
        }

        public void UpdateTypedText(string typed)
        {
            typedSentenceText.color = normalTextColor;
            typedSentenceText.text = typed;
        }

        public void ShowTypoFeedback(string currentTyped, char wrongChar)
        {
            typedSentenceText.color = typoColor;
            typedSentenceText.text = currentTyped + wrongChar;
        }

        public void UpdateTimerBar(float current, float max)
        {
            // Assuming your Image component is set to "Image Type: Filled"
            // This will drain from 1 down to 0 as time ticks down
            timerBarFill.fillAmount = Mathf.Clamp01(current / max);
        }

        public void UpdateTypoSlots(int typosLeft)
        {
            // If typosLeft is 3, all are green. If 2, the last one turns red, etc.
            for (int i = 0; i < typoSlots.Length; i++)
            {
                if (i < typosLeft)
                {
                    typoSlots[i].color = activeSlotColor;
                }
                else
                {
                    typoSlots[i].color = usedSlotColor;
                }
            }
        }
    }
}