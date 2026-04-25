using UnityEngine;
using UnityEngine.InputSystem;

namespace DisOriented.Narrative
{
    /// <summary>
    /// Placed on the bed in the Room scene.
    /// Component starts disabled — ArrivalSequenceManager enables it when sleep is offered.
    /// Hovering scales the bed up; clicking triggers the sleep transition.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class SleepHotspot : MonoBehaviour
    {
        [SerializeField] private string promptText = "[ Sleep ]";
        [SerializeField] private float hoverScaleMultiplier = 1.05f;

        private Camera _mainCam;
        private Vector3 _originalScale;
        private bool _hovered;

        private void Awake()
        {
            enabled = false;   // start disabled; ArrivalSequenceManager enables it
        }

        private void Start()
        {
            _mainCam = Camera.main;
            _originalScale = transform.localScale;
        }

        private void OnDisable()
        {
            // Reset scale so the bed doesn't stay enlarged if disabled while hovered
            if (_hovered)
            {
                transform.localScale = _originalScale;
                _hovered = false;
            }
        }

        private void Update()
        {
            if (_mainCam == null) _mainCam = Camera.main;
            if (_mainCam == null) return;

            Ray ray = _mainCam.ScreenPointToRay(Mouse.current.position.ReadValue());
            bool hitting = Physics.Raycast(ray, out RaycastHit hit, 100f) && hit.collider.gameObject == gameObject;

            if (hitting && !_hovered) OnHoverEnter();
            else if (!hitting && _hovered) OnHoverExit();

            if (_hovered && Mouse.current.leftButton.wasPressedThisFrame)
            {
                Debug.Log("[SLEEPHOTSPOT] Player chose to sleep.");
                transform.localScale = _originalScale;
                _hovered = false;
                enabled = false;
                ArrivalSequenceManager.Instance?.OnSleepActivated();
            }
        }

        private void OnHoverEnter()
        {
            _hovered = true;
            transform.localScale = _originalScale * hoverScaleMultiplier;
        }

        private void OnHoverExit()
        {
            _hovered = false;
            transform.localScale = _originalScale;
        }
    }
}