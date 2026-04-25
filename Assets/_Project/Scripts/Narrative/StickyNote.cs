using DisOriented.Data;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DisOriented.Core
{
    [RequireComponent(typeof(Collider))]
    public class StickyNoteInteractable : MonoBehaviour
    {
        // Global event that the UI can listen to when ANY sticky note is clicked
        public static event Action<string> OnStickyNoteClicked;

        [Header("Configuration")]
        [TextArea(3, 10)] // Makes the text box bigger in the Inspector
        [SerializeField] private string tutorialText = "Write your tutorial tip here!";

        [Header("Visual Feedback")]
        [SerializeField] private GameObject highlightEffect;
        [SerializeField] private float hoverScaleMultiplier = 1.05f;

        private Vector3 _originalScale;
        private bool _isHovered;
        private Camera _mainCam;

        private void Start()
        {
            _originalScale = transform.localScale;
            _mainCam = Camera.main;
            if (highlightEffect != null) highlightEffect.SetActive(false);
        }

        private void Update()
        {
            var gsm = GameStateManager.Instance;
            // Only allow interaction if we are actively in the Room state
            if (gsm == null || gsm.CurrentState != GameState.Room) return;

            // Raycast from mouse to detect hover using New Input System
            Ray ray = _mainCam.ScreenPointToRay(Mouse.current.position.ReadValue());
            bool hitting = Physics.Raycast(ray, out RaycastHit hit, 100f) && hit.collider.gameObject == gameObject;

            if (hitting && !_isHovered) OnHoverEnter();
            else if (!hitting && _isHovered) OnHoverExit();

            // Click detection
            if (hitting && Mouse.current.leftButton.wasPressedThisFrame)
            {
                OnClicked();
            }
        }

        private void OnHoverEnter()
        {
            _isHovered = true;
            transform.localScale = _originalScale * hoverScaleMultiplier;
            if (highlightEffect != null) highlightEffect.SetActive(true);
        }

        private void OnHoverExit()
        {
            _isHovered = false;
            transform.localScale = _originalScale;
            if (highlightEffect != null) highlightEffect.SetActive(false);
        }

        private void OnClicked()
        {
            // Un-hover visually before opening the UI
            OnHoverExit();

            // Fire the event with the specific text for this note
            Debug.Log($"[STICKY NOTE] Clicked! Showing text: {tutorialText}");
            OnStickyNoteClicked?.Invoke(tutorialText);
        }
    }
}