using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace DisOriented.Minigames.SocialCues
{
    public class ComfortMeter : MonoBehaviour
    {
        [SerializeField] private Image fillBar;
        [SerializeField] private Image warningGlow;
        [SerializeField] private float warningThreshold = 0.3f;

        private float _maxTime;
        private float _remaining;
        private bool _isActive;
        private Sequence _warningPulse;

        public float NormalizedValue => _remaining / _maxTime;
        public bool IsExpired => _remaining <= 0f;

        public event System.Action OnComfortExpired;

        public void StartTimer(float duration)
        {
            _maxTime = duration;
            _remaining = duration;
            _isActive = true;
            if (warningGlow != null)
            {
                warningGlow.gameObject.SetActive(false);
                warningGlow.color = new Color(1f, 0.3f, 0.2f, 0f);
            }
        }

        public void StopTimer()
        {
            _isActive = false;
            _warningPulse?.Kill();
        }

        private void Update()
        {
            if (!_isActive) return;

            _remaining -= Time.deltaTime;
            _remaining = Mathf.Max(0f, _remaining);

            //Update fill bar
            if (fillBar != null)
            {
                fillBar.fillAmount = NormalizedValue;
                fillBar.color = Color.Lerp(Color.red, Color.green, NormalizedValue);
            }

            //Warning pulse when low
            if (NormalizedValue <= warningThreshold && _warningPulse == null)
            {
                if (warningGlow != null)
                {
                    warningGlow.gameObject.SetActive(true);
                    _warningPulse = DOTween.Sequence()
                        .Append(warningGlow.DOFade(0.5f, 0.4f))
                        .Append(warningGlow.DOFade(0f, 0.4f))
                        .SetLoops(-1);
                }
            }

            if (_remaining <= 0f)
            {
                _isActive = false;
                _warningPulse?.Kill();
                OnComfortExpired?.Invoke();
            }
        }

    }
}


