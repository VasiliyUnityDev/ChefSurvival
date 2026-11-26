using System.Collections.Generic;
using UnityEngine;

namespace SurvivalGame.Core
{
    /// <summary>Request-based pause: the game is stopped while at least one request exists (skill choice, menu, etc.).</summary>
    public class GamePause : MonoBehaviour
    {
        private readonly HashSet<object> requests = new HashSet<object>();

        public bool IsPaused => requests.Count > 0;

        public void Request(object owner)
        {
            requests.Add(owner);
            Apply();
        }

        public void Release(object owner)
        {
            requests.Remove(owner);
            Apply();
        }

        private void Apply() => Time.timeScale = IsPaused ? 0f : 1f;

        private void OnDestroy() => Time.timeScale = 1f;
    }
}
