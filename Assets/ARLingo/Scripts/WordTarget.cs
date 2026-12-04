// Note: this script was written with the help of an AI assistant (Claude, by Anthropic). See README.md > AI disclosure.
using TMPro;
using UnityEngine;
using Vuforia;

namespace ARLingo
{
    /// <summary>
    /// Put this on each Image Target. It listens to Vuforia's tracking status and,
    /// when the card is found/lost, tells WordManager (sound, counter, speaker button)
    /// and plays the model's pop-in animation.
    /// The "ARLingo > 3 Setup Selected Target" menu fills in every field for you.
    /// </summary>
    [RequireComponent(typeof(ObserverBehaviour))]
    public class WordTarget : MonoBehaviour
    {
        [SerializeField] private string spanishWord;
        [SerializeField] private string englishWord;
        [SerializeField] private AudioClip spanishClip;
        [SerializeField] private AudioClip englishClip;
        [SerializeField] private ModelAnimator model;
        [SerializeField] private TMP_Text worldLabel;

        public string SpanishWord => spanishWord;
        public string EnglishWord => englishWord;
        public AudioClip SpanishClip => spanishClip;
        public AudioClip EnglishClip => englishClip;
        public bool IsTracked => _isTracked;

        private ObserverBehaviour _observer;
        private bool _isTracked;

        private void Awake()
        {
            _observer = GetComponent<ObserverBehaviour>();
            if (worldLabel != null) worldLabel.text = spanishWord;
        }

        private void OnEnable()
        {
            if (_observer == null) _observer = GetComponent<ObserverBehaviour>();
            _observer.OnTargetStatusChanged += HandleStatusChanged;
        }

        private void OnDisable()
        {
            if (_observer != null) _observer.OnTargetStatusChanged -= HandleStatusChanged;
            SetTracked(false);
        }

        private void HandleStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
        {
            // TRACKED = seen right now, EXTENDED_TRACKED = briefly out of view but still positioned.
            bool nowTracked = status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED;
            SetTracked(nowTracked);
        }

        private void SetTracked(bool tracked)
        {
            if (tracked == _isTracked) return;
            _isTracked = tracked;

            if (tracked)
            {
                if (model != null) model.PlayIntro();
                if (WordManager.Instance != null) WordManager.Instance.TargetFound(this);
            }
            else
            {
                if (WordManager.Instance != null) WordManager.Instance.TargetLost(this);
            }
        }
    }
}
