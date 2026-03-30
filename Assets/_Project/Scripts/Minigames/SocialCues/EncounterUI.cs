using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using DisOriented.Narrative.Core;

namespace DisOriented.Minigames.SocialCues
{
    public class EncounterUI : MonoBehaviour
    {
        [Header("Character Display")]
        [SerializeField] private Image portraitImage;
        [SerializeField] private TextMeshProUGUI nameLabel;
        [SerializeField] private Image personalColourSwatch;

        [Header("Dialogue")]
        [SerializeField] private TextMeshProUGUI hintText;
        [SerializeField] private TypewriterEffect typewriter;

        [Header("Result Reveal")]
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private Image playerGuessSwatch;
        [SerializeField] private Image targetColourSwatch;
        [SerializeField] private TextMeshProUGUI reactionText;
        [SerializeField] private TextMeshProUGUI scoreText;

        private void Awake()
        {
            typewriter.Initialize(hintText);
            if (resultPanel != null) resultPanel.SetActive(false);
        }

        ///<summary>Set uyp the encounter display</summary>
        public void ShowEncounter(SocialEncounter encounter)
        {
            gameObject.SetActive(true);
            if (resultPanel != null) resultPanel.SetActive(false);

            //Character info
            nameLabel.text = encounter.characterName;
            if (encounter.portrait != null)
                portraitImage.sprite = encounter.portrait;
            personalColourSwatch.color = encounter.personalColour;

            //Play hint with typewriter
            typewriter.Play(encounter.hintDialogue);
        }

        ///<summary>Show the result comparison after submission</summary>
        public void ShowResult(
                Color playerGuess, Color target,
                MatchQuality quality, int points,
                string reactionLine)
        {
            resultPanel.SetActive(true);

            playerGuessSwatch.color = playerGuess;
            targetColourSwatch.color = target;

            //Animate the target reveal
            targetColourSwatch.transform.DOKill();
            targetColourSwatch.transform.DOScale(Vector3.one, 0.4f)
                .From(Vector3.zero).SetEase(Ease.OutBack);

            reactionText.text = reactionLine;
            scoreText.text = quality == MatchQuality.Perfect ? $"PERFECT! +{points}" : $"+{points}";

            //Colour the score text based on quality
            scoreText.color = quality switch
            {
                MatchQuality.Perfect => new Color(1f, 0.84f, 0f), // Gold
                MatchQuality.Good => new Color(0.3f, 0.9f, 0.3f), // Green
                MatchQuality.Ok => new Color(1f, 0.7f, 0.3f),     // Orange
                _ => new Color(0.7f, 0.7f, 0.7f),                 // Grey
            };
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

    }
}

