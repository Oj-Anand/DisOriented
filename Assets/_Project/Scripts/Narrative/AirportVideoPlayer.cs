using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

namespace DisOriented.Narrative
{
    /// <summary>
    /// Plays the airport arrival video on a full-screen RawImage, layers the
    /// cab voiceover audio on top during the last N seconds, and signals completion
    /// when both have finished. Lives on a GameObject in the AirportVideo scene.
    ///
    /// ArrivalSequenceManager listens for OnVideoComplete to know when to load the Room.
    /// </summary>
    [RequireComponent(typeof(VideoPlayer))]
    public class AirportVideoPlayer : MonoBehaviour
    {
        // ─── Inspector ────────────────────────────────────────────────────────────
        [Header("Rendering")]
        [Tooltip("Full-screen RawImage that the video renders into.")]
        [SerializeField] private RawImage videoSurface;
        [Tooltip("RenderTexture the VideoPlayer writes to. Create in Project: Create > Render Texture. 1920x1080 is fine.")]
        [SerializeField] private RenderTexture videoRenderTexture;

        [Header("Video")]
        [Tooltip("The airport arrival clip (has audio baked in).")]
        [SerializeField] private VideoClip videoClip;

        [Header("Voiceover Layer")]
        [Tooltip("AudioSource for the cab VO phone-call recording. Separate from the video's own audio.")]
        [SerializeField] private AudioSource voiceoverSource;
        [Tooltip("Cab voiceover clip — layered on top in the final stretch of the video.")]
        [SerializeField] private AudioClip voiceoverClip;
        [Tooltip("Seconds from the START of the video when the VO should begin. Eyeball this once you preview.")]
        [SerializeField] private float voiceoverStartTime = 6f;

        [Header("Fade")]
        [Tooltip("CanvasGroup on the RawImage's parent for fade in/out.")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private float fadeInDuration = 0.4f;
        [SerializeField] private float fadeOutDuration = 0.6f;

        // ─── State ────────────────────────────────────────────────────────────────
        private VideoPlayer _videoPlayer;
        private bool _vocStarted;
        private bool _completed;

        /// <summary>Fires once when both the video and the VO have finished playing.</summary>
        public event Action OnVideoComplete;

        // ─────────────────────────────────────────────────────────────────────────
        //  UNITY
        // ─────────────────────────────────────────────────────────────────────────

        private void Awake()
        {
            _videoPlayer = GetComponent<VideoPlayer>();

            // Configure VideoPlayer
            _videoPlayer.playOnAwake = false;
            _videoPlayer.isLooping = false;
            _videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            _videoPlayer.targetTexture = videoRenderTexture;
            _videoPlayer.audioOutputMode = VideoAudioOutputMode.Direct;  // use the clip's baked-in audio
            if (videoClip != null) _videoPlayer.clip = videoClip;

            // Point the RawImage at the RenderTexture
            if (videoSurface != null) videoSurface.texture = videoRenderTexture;

            // Start hidden
            if (canvasGroup != null) canvasGroup.alpha = 0f;
        }

        private void Start()
        {
            StartCoroutine(PlaySequence());
        }

        private void Update()
        {
            #if UNITY_EDITOR || DEVELOPMENT_BUILD
            // Skip in editor or dev builds only; stripped from production builds.
            if (Keyboard.current.spaceKey.wasPressedThisFrame || Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (!_completed) SkipToEnd();
            }
            #endif

            // Fire the VO once we cross the start time
            if (!_vocStarted && _videoPlayer.isPlaying &&
                _videoPlayer.time >= voiceoverStartTime && voiceoverClip != null)
            {
                _vocStarted = true;
                voiceoverSource.clip = voiceoverClip;
                voiceoverSource.Play();
                Debug.Log($"[AIRPORTVIDEO] VO layered at t={_videoPlayer.time:F2}s");
            }
        }

        // ─────────────────────────────────────────────────────────────────────────
        //  SEQUENCE
        // ─────────────────────────────────────────────────────────────────────────

        private IEnumerator PlaySequence()
        {
            // Prepare the video (pre-buffers it so playback is smooth)
            _videoPlayer.Prepare();
            while (!_videoPlayer.isPrepared) yield return null;

            // Fade in the canvas
            yield return FadeCanvas(0f, 1f, fadeInDuration);

            _videoPlayer.Play();
            Debug.Log("[AIRPORTVIDEO] Video started.");

            // Wait until the video finishes naturally
            while (_videoPlayer.isPlaying) yield return null;

            // If the VO is still playing (edge case: VO longer than remaining video), wait for it
            while (voiceoverSource != null && voiceoverSource.isPlaying) yield return null;

            yield return FadeCanvas(1f, 0f, fadeOutDuration);

            Complete();
        }

        private IEnumerator FadeCanvas(float from, float to, float duration)
        {
            if (canvasGroup == null) yield break;

            float elapsed = 0f;
            canvasGroup.alpha = from;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
                yield return null;
            }
            canvasGroup.alpha = to;
        }

        private void SkipToEnd()
        {
            Debug.Log("[AIRPORTVIDEO] Skipped.");
            _videoPlayer.Stop();
            if (voiceoverSource != null && voiceoverSource.isPlaying) voiceoverSource.Stop();
            StopAllCoroutines();
            StartCoroutine(FadeOutAndComplete());
        }

        private IEnumerator FadeOutAndComplete()
        {
            yield return FadeCanvas(canvasGroup != null ? canvasGroup.alpha : 1f, 0f, fadeOutDuration);
            Complete();
        }

        private void Complete()
        {
            if (_completed) return;
            _completed = true;
            Debug.Log("[AIRPORTVIDEO] Complete. Signalling ArrivalSequenceManager.");
            OnVideoComplete?.Invoke();
        }
    }
}
