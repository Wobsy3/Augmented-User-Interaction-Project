// Note: this script was written with the help of an AI assistant (Claude, by Anthropic). See README.md > AI disclosure.
using UnityEngine;

namespace ARLingo
{
    /// <summary>Keeps the floating word label facing the camera and upright on screen.</summary>
    public class Billboard : MonoBehaviour
    {
        private void LateUpdate()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position, cam.transform.up);
        }
    }
}
