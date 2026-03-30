using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DisOriented.Narrative.Core
{
    /// <summary>
    /// Dyamically creates single and multiple choice buttons for dialogue
    /// </summary>
    public class ChoicePresenter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform buttonContainer;
        [SerializeField] private GameObject choiceButtonPrefab;

        [Header("Multi-Select")]
        [SerializeField] private TextMeshProUGUI instructionLabel;

        private List<GameObject> _activeButtons = new List<GameObject>();
        private int _maxSelections;
        private int _selectionsMade;

        ///<summary>Fires when a choice is selected</summary>
        public event Action<int> OnChoiceSelected;

        ///<summary>Present a srt of choices from a DialogueChoiceEvent</summary>
        public void ShowChoices(DialogueChoiceEvent e)
        {
            ClearButtons();
            _maxSelections = e.MaxSelections;
            _selectionsMade = 0;

            if (instructionLabel != null)
            {
                if (_maxSelections > 1)
                    instructionLabel.text = $"Choose {_maxSelections}:";
                else
                    instructionLabel.text = "";
            }

            for (int i = 0; i < e.Choices.Count; i++)
            {
                var choice = e.Choices[i];
                var go = Instantiate(choiceButtonPrefab, buttonContainer);
                go.SetActive(true);

                var label = go.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null) label.text = choice.text;

                var btn = go.GetComponent<Button>();
                int index = i; //Capture for closure
                btn.onClick.AddListener(() => HandleChoiceClicked(index, btn));

                _activeButtons.Add(go);
            }

            gameObject.SetActive(true);
        }

        /// <summary>Hide and clear all choice buttons.</summary>
        public void Hide()
        {
            ClearButtons();
            gameObject.SetActive(false);
        }

        private void HandleChoiceClicked(int index, Button clickedButton)
        {
            _selectionsMade++;

            //Disable the clicked button (can't re-pick)
            clickedButton.interactable = false;

            //dim the selected button
            var label = clickedButton.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null) label.alpha = 0.5f;

            OnChoiceSelected?.Invoke(index);

            //If all selections made, disable remaining buttons
            if (_selectionsMade >= _maxSelections)
            {
                foreach (var go in _activeButtons)
                {
                    var btn = go.GetComponent<Button>();
                    if (btn != null) btn.interactable = false;
                }
            }
            //Update instruction label
            if (instructionLabel != null && _maxSelections > 1)
            {
                int remaining = _maxSelections - _selectionsMade;
                instructionLabel.text = remaining > 0 ? $"Choose {remaining} more:": "";
            }

        }

        private void ClearButtons()
        {
            foreach (var go in _activeButtons)
                Destroy(go);
            _activeButtons.Clear();
        }

    }
}

