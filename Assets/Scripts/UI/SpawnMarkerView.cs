using TMPro;
using UnityEngine;

namespace SurvivalGame.UI
{
    /// <summary>Enemy zone badge: a red circle with a skull and the number of enemies that will come out of it.</summary>
    public class SpawnMarkerView : MonoBehaviour
    {
        [SerializeField] private TMP_Text countLabel;
        [SerializeField] private GameObject badge;

        private int shown = -1;

        public RectTransform Rect => (RectTransform)transform;

        public void SetCount(int count)
        {
            if (count == shown) return;
            shown = count;
            badge.SetActive(count > 0);
            countLabel.SetText("{0}", count);
        }
    }
}
