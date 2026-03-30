using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DisOriented.Minigames.SocialCues
{
    /// <summary>
    /// RGB slider colour mixing interface with live preview
    /// </summary>
    public class ColourSliderUI : MonoBehaviour
    {
        [Header("Sliders")]
        [SerializeField] private Slider redSlider;
        [SerializeField] private Slider greenSlider;
        [SerializeField] private Slider blueSlider;

        [Header("Slider Tints")]
        [SerializeField] private Image redFill;
        [SerializeField] private Image greenFill;
        [SerializeField] private Image blueFill;

        [Header("Preview")]
        [SerializeField] private Image colourPreview;
        [SerializeField] private TextMeshProUGUI hexLabel;

        [Header("Submit")]
        [SerializeField] private Button submitButton;

        public Color CurrentMix { get; private set; }

        public event System.Action<Color> OnColourSubmitted;

        private void Awake()
        {
            redSlider.onValueChanged.AddListener(_ => UpdatePreview());
            greenSlider.onValueChanged.AddListener(_ => UpdatePreview());
            blueSlider.onValueChanged.AddListener(_ => UpdatePreview());
            submitButton.onClick.AddListener(Submit);
        }

        ///<summary>Reset sliders to defaults and show the panel</summary>
        public void Show(float defaultR, float defaultG, float defaultB)
        {
            redSlider.value = defaultR;
            greenSlider.value = defaultG;
            blueSlider.value = defaultB;
            submitButton.interactable = true;
            gameObject.SetActive(true);
            UpdatePreview();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        ///<summary>Force submit the current mix when comfort meter times out</summary>
        public void ForceSubmit()
        {
            Submit();
        }

        private void Submit()
        {
            submitButton.interactable = false;
            OnColourSubmitted?.Invoke(CurrentMix);
        }

        private void UpdatePreview()
        {
            CurrentMix = new Color(redSlider.value, greenSlider.value, blueSlider.value);
            if (colourPreview != null) colourPreview.color = CurrentMix;
            if (hexLabel != null)
                hexLabel.text = $"#{ColorUtility.ToHtmlStringRGB(CurrentMix)}";

            //Tint slider fills to their channel colour
            if (redFill != null) redFill.color = new Color(redSlider.value, 0f, 0f);
            if (greenFill != null) greenFill.color = new Color(0f, greenSlider.value, 0f);
            if (blueFill != null) blueFill.color = new Color(0f, 0f, blueSlider.value);
        }

    }
}

