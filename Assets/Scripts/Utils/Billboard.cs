using UnityEngine;

namespace SurvivalGame.Utils
{
    /// <summary>Turns the object (e.g. world-space UI) towards the camera.</summary>
    public class Billboard : MonoBehaviour
    {
        private Transform view;

        private void LateUpdate()
        {
            if (view == null)
            {
                if (Camera.main == null) return;
                view = Camera.main.transform;
            }
            transform.rotation = view.rotation;
        }
    }
}
