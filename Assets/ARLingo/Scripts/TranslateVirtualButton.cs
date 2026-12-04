// Note: this script was written with the help of an AI assistant (Claude, by Anthropic). See README.md > AI disclosure.
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace ARLingo
{
    /// <summary>
    /// AR "virtual button" anchored on the card. Vuforia 11 no longer has Virtual Buttons,
    /// so this places an invisible touch hotspot exactly over the printed yellow
    /// "COVER: ENGLISH" chip. Tapping the chip on screen while the card is tracked plays the
    /// English word and shows "taza = mug" for a few seconds.
    /// </summary>
    public class TranslateVirtualButton : MonoBehaviour
    {
        [SerializeField] private WordTarget target;
        [SerializeField] private float cooldownSeconds = 1f;

        [Header("Chip position on the card (0-1, from the top-left of the image)")]
        [SerializeField] private Vector2 chipMin = new Vector2(0.63f, 0.89f);
        [SerializeField] private Vector2 chipMax = new Vector2(0.97f, 0.96f);
        [SerializeField, Tooltip("Extra margin around the chip so it's easy to hit with a thumb (fraction of card).")]
        private float touchPadding = 0.04f;
        [SerializeField, Tooltip("Printed card size in metres (filled in by the ARLingo tools). 0 = read it from Vuforia.")]
        private Vector2 cardSizeMetres;

        private Collider _hotspot;
        private float _nextAllowedTime;

        private void Start()
        {
            if (target == null) target = GetComponent<WordTarget>();
            _hotspot = BuildHotspot();
        }

        private Collider BuildHotspot()
        {
            Vector2 size = cardSizeMetres.x > 0.001f ? cardSizeMetres : CardSize.Get(gameObject);
            float k = CardSize.LocalPerMetre(gameObject, size);
            float w = size.x * k, h = size.y * k;

            // Image targets lie flat in the X-Z plane: +X is right, +Z is the top of the image.
            float uMin = chipMin.x - touchPadding, uMax = chipMax.x + touchPadding;
            float vMin = chipMin.y - touchPadding, vMax = chipMax.y + touchPadding;
            Vector3 center = new Vector3(((uMin + uMax) * 0.5f - 0.5f) * w, 0f, (0.5f - (vMin + vMax) * 0.5f) * h);
            Vector3 extent = new Vector3((uMax - uMin) * w, 0.02f * w, (vMax - vMin) * h);

            GameObject go = new GameObject("EnglishHotspot");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = center;
            BoxCollider box = go.AddComponent<BoxCollider>();
            box.size = extent;
            return box;
        }

        private void Update()
        {
            if (_hotspot == null || target == null || !target.IsTracked) return;
            if (!TryGetTap(out Vector2 screenPos)) return;

            Camera cam = Camera.main;
            if (cam == null) return;
            if (Physics.Raycast(cam.ScreenPointToRay(screenPos), out RaycastHit hit, 10f) && hit.collider == _hotspot)
                Press();
        }

        private void Press()
        {
            if (Time.time < _nextAllowedTime) return;
            _nextAllowedTime = Time.time + cooldownSeconds;
            if (WordManager.Instance != null) WordManager.Instance.ShowEnglish(target);
        }

        private static bool TryGetTap(out Vector2 pos)
        {
            pos = default;
#if ENABLE_INPUT_SYSTEM
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return false;
            pos = pointer.position.ReadValue();
#else
            if (!Input.GetMouseButtonDown(0)) return false;
            pos = Input.mousePosition;
#endif
            // Don't steal taps meant for the on-screen "Hear it" button.
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return false;
            return true;
        }
    }
}
