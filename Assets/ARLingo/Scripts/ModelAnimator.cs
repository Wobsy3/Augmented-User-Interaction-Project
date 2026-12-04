// Note: this script was written with the help of an AI assistant (Claude, by Anthropic). See README.md > AI disclosure.
using UnityEngine;

namespace ARLingo
{
    /// <summary>
    /// Minor animation for the 3D model: a springy pop-in when the card is found,
    /// then a slow spin and a gentle bob. Sits on the model root (child of the Image Target).
    /// </summary>
    public class ModelAnimator : MonoBehaviour
    {
        [SerializeField] private float spinSpeed = 25f;      // degrees per second
        [SerializeField] private float bobHeight = 0.03f;    // in local units
        [SerializeField] private float bobSpeed = 2f;
        [SerializeField] private float introDuration = 0.45f;

        private Vector3 _baseScale;
        private Vector3 _basePos;
        private float _introT = 1f;

        private void Awake()
        {
            _baseScale = transform.localScale;
            _basePos = transform.localPosition;
        }

        /// <summary>Restart the pop-in (called by WordTarget when the card is found).</summary>
        public void PlayIntro()
        {
            _introT = 0f;
        }

        private void Update()
        {
            if (_introT < 1f)
            {
                _introT += Time.deltaTime / Mathf.Max(0.01f, introDuration);
                transform.localScale = _baseScale * EaseOutBack(Mathf.Clamp01(_introT));
            }

            transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.Self);
            transform.localPosition = _basePos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
        }

        private static float EaseOutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + c1 * u * u;
        }
    }
}
