using UnityEngine;

namespace SurvivalGame.Core
{
    /// <summary>Locks the frame rate once at startup, before the first scene loads.</summary>
    public static class FrameRateLock
    {
        public const int TargetFps = 60;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Apply()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = TargetFps;
        }
    }
}
