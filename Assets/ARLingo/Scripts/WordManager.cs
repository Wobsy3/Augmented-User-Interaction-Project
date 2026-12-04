// Note: this script was written with the help of an AI assistant (Claude, by Anthropic). See README.md > AI disclosure.
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ARLingo
{
    /// <summary>
    /// One per scene (the "ARLingo > 2 Build Managers and UI" menu creates it).
    /// Owns all audio playback (ambient loop, "found it" chime, pronunciation clips),
    /// the on-screen hint, the words-learned counter, and the speaker button visibility.
    /// </summary>
    public class WordManager : MonoBehaviour
    {
        public static WordManager Instance { get; private set; }

        [Header("Audio")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource voiceSource;
        [SerializeField] private AudioSource ambientSource;
        [SerializeField] private AudioClip foundClip;
        [SerializeField] private AudioClip tapClip;
        [SerializeField, Tooltip("Plays the quiet background loop. Off by default.")]
        private bool playAmbient = false;
        [SerializeField, Range(0f, 1f)] private float ambientVolume = 0.25f;

        [Header("UI")]
        [SerializeField] private TMP_Text hintLabel;
        [SerializeField] private TMP_Text wordCountLabel;
        [SerializeField] private GameObject speakerButton;

        private readonly List<WordTarget> _tracked = new List<WordTarget>();
        private readonly HashSet<string> _wordsSeen = new HashSet<string>();
        private WordTarget _englishTarget;
        private float _englishUntil;

        /// <summary>The most recently found card that is still in view.</summary>
        public WordTarget Current => _tracked.Count > 0 ? _tracked[_tracked.Count - 1] : null;
        public IReadOnlyCollection<string> WordsSeen => _wordsSeen;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            if (ambientSource != null)
            {
                ambientSource.loop = true;
                ambientSource.volume = ambientVolume;
                if (playAmbient && ambientSource.clip != null && !ambientSource.isPlaying) ambientSource.Play();
                else if (!playAmbient) ambientSource.Stop();
            }
            RefreshUI();
        }

        private void Update()
        {
            // Translation text is shown for a few seconds after the virtual button is covered.
            if (_englishTarget != null && Time.time > _englishUntil)
            {
                _englishTarget = null;
                RefreshUI();
            }
        }

        // ---- called by WordTarget ----

        public void TargetFound(WordTarget target)
        {
            _tracked.Remove(target);
            _tracked.Add(target);
            _wordsSeen.Add(target.SpanishWord);

            if (sfxSource != null && foundClip != null) sfxSource.PlayOneShot(foundClip);
            RefreshUI();
        }

        public void TargetLost(WordTarget target)
        {
            _tracked.Remove(target);
            if (_englishTarget == target) _englishTarget = null;
            RefreshUI();
        }

        // ---- called by the GUI speaker button ----

        public void PlaySpanish()
        {
            WordTarget t = Current;
            if (t == null) return;
            PlayVoice(t.SpanishClip, 0f);
        }

        // ---- called by the Vuforia virtual button ----

        public void ShowEnglish(WordTarget target)
        {
            if (target == null) return;
            if (sfxSource != null && tapClip != null) sfxSource.PlayOneShot(tapClip);
            PlayVoice(target.EnglishClip, 0.15f);

            _englishTarget = target;
            _englishUntil = Time.time + 3f;
            RefreshUI();
        }

        private void PlayVoice(AudioClip clip, float delay)
        {
            if (voiceSource == null || clip == null) return;
            voiceSource.Stop();
            voiceSource.clip = clip;
            if (delay > 0f) voiceSource.PlayDelayed(delay);
            else voiceSource.Play();
        }

        private void RefreshUI()
        {
            if (wordCountLabel != null)
                wordCountLabel.text = _wordsSeen.Count == 1 ? "1 word today" : $"{_wordsSeen.Count} words today";

            if (hintLabel != null)
            {
                if (_englishTarget != null)
                    hintLabel.text = $"{_englishTarget.SpanishWord} = {_englishTarget.EnglishWord}";
                else if (Current != null)
                    hintLabel.text = Current.SpanishWord;
                else
                    hintLabel.text = "Point the camera at a card";
            }

            // UX: only show the speaker button when there is something to say.
            if (speakerButton != null) speakerButton.SetActive(Current != null);
        }
    }
}
