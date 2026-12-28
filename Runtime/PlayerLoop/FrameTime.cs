using UnityEngine;

namespace RPGFramework.Core.PlayerLoop
{
    /// <summary>
    /// How long a frame lasts for what counts real time: a fade, a message's typing, a clock. The time scale leaves it alone.
    /// In the editor it follows <see cref="Time.captureDeltaTime" />, which <see cref="Time.unscaledDeltaTime" /> does not, so a
    /// game recorded or tested there at a frame length of its own keeps all of it in step.
    /// </summary>
    public static class FrameTime
    {
        /// <summary>Seconds since the last frame, whatever the time scale.</summary>
#if UNITY_EDITOR
        public static float Unscaled => Time.captureDeltaTime > 0f ? Time.captureDeltaTime : Time.unscaledDeltaTime;
#else
        public static float Unscaled => Time.unscaledDeltaTime;
#endif
    }
}
