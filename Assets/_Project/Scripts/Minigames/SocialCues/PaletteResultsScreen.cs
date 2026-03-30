using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

namespace DisOriented.Minigames.SocialCues
{
    public class PaletteResultsScreen : MonoBehaviour
    {
        [Header("Palette Display")]
        [SerializeField] private Image[] originalPaletteSwatches;
        [SerializeField] private Image[] currentPaletteSwatches;
        [SerializeField] private TextMeshProUGUI originalLabel;
        [SerializeField] private TextMeshProUGUI currentLabel;

        [Header("Score Summary")]
        [SerializeField] private TextMeshProUGUI totalScoreText;
        [SerializeField] private TextMeshProUGUI shiftPercentText;

        [Header("Narrative Beat")]
        [SerializeField] private TextMeshProUGUI closingText;

        [Header("Continue")]
        [SerializeField] private Button continueButton;
        [SerializeField] private GameObject panel;

        [Header("Animation")]
        [SerializeField] private float swatchRevealDelay = 0.3f;
        [SerializeField] private float swatchAnimDuration = 0.4f;

        public event System.Action OnContinuePressed;

        private void Awake()
        {
            panel.SetActive(false);
            continueButton.onClick.AddListener(() => OnContinuePressed?.Invoke());
        }

        public void Show(PaletteTracker palette,int totalScore,int encounterCount)
        {
            panel.SetActive(true);
            continueButton.interactable = false;

            totalScoreText.text = $"Aura Points: {totalScore}";

            float shift = palette.GetTotalShift();
            shiftPercentText.text = $"Identity Shift: {shift * 100f:F0}%";

            //Set closing text based on shift amount
            if (shift < 0.15f)
                closingText.text = "You stayed true to yourself tonight.";
            else if (shift < 0.4f)
                closingText.text = "You adapted a little. That's how it starts.";
            else
                closingText.text = "You changed a lot tonight. Was it worth it?";

            originalLabel.text = "You arrived as:";
            currentLabel.text = "You left as:";

            StartCoroutine(AnimatePaletteReveal(palette));
        }

        private IEnumerator AnimatePaletteReveal(PaletteTracker palette)
        {
            //reveal original palette
            for (int i = 0; i < originalPaletteSwatches.Length; i++)
            {
                if (i < palette.OriginalPalette.Length)
                {
                    var swatch = originalPaletteSwatches[i];
                    swatch.color = palette.OriginalPalette[i];
                    swatch.transform.DOScale(Vector3.one, swatchAnimDuration)
                        .From(Vector3.zero).SetEase(Ease.OutBack);
                    yield return new WaitForSeconds(swatchRevealDelay);
                }
            }

            yield return new WaitForSeconds(0.8f);

            //reveal current palette
            for (int i = 0; i < currentPaletteSwatches.Length; i++)
            {
                if (i < palette.CurrentPalette.Length)
                {
                    var swatch = currentPaletteSwatches[i];
                    swatch.color = palette.CurrentPalette[i];
                    swatch.transform.DOScale(Vector3.one, swatchAnimDuration)
                        .From(Vector3.zero).SetEase(Ease.OutBack);
                    yield return new WaitForSeconds(swatchRevealDelay);
                }
            }

            yield return new WaitForSeconds(1f);
            continueButton.interactable = true;
        }

        public void Hide()
        {
            panel.SetActive(false);
        }

    }
}

