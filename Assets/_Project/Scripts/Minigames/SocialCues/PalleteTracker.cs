using UnityEngine;

namespace DisOriented.Minigames.SocialCues
{
    /// <summary>
    /// Track pallete changes across enoucnters
    /// Compares to original on encounter end 
    /// </summary>
    public class PaletteTracker : MonoBehaviour
    {
        private Color[] _originalPalette;
        private Color[] _currentPalette;
        private float _blendStrength;

        public Color[] OriginalPalette => _originalPalette;
        public Color[] CurrentPalette => _currentPalette;

        /// <summary> Fires when pallete chages</summary>
        public event System.Action<Color[]> OnPaletteChanged;

        public void Initialize(Color[] startingPalette, float blendStrength)
        {
            _blendStrength = blendStrength;

            //Deep copy the starting palette
            _originalPalette = new Color[startingPalette.Length];
            _currentPalette = new Color[startingPalette.Length];
            for (int i = 0; i < startingPalette.Length; i++)
            {
                _originalPalette[i] = startingPalette[i];
                _currentPalette[i] = startingPalette[i];
            }
        }

        /// <summary>
        /// Absorb a guessed color into the pallete
        /// called after each enounter
        /// </summary>
        public void AbsorbColour(Color guessedColour)
        {
            _currentPalette = ColourMixerUtils.BlendIntoPalette(
                _currentPalette, guessedColour, _blendStrength);
            OnPaletteChanged?.Invoke(_currentPalette);
        }

        ///<summary>Calculate how much the pallete has shifted overall from 0 -1</summary>
        public float GetTotalShift()
        {
            float totalDist = 0f;
            for (int i = 0; i < _originalPalette.Length; i++)
            {
                totalDist += ColourMixerUtils.ColourDistance(
                    _originalPalette[i], _currentPalette[i]);
            }
            float maxPossible = Mathf.Sqrt(3f) * _originalPalette.Length;
            return Mathf.Clamp01(totalDist / maxPossible);
        }

    }
}

