using System;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
#endif

namespace RPGFramework.Core.Display
{
    /// <summary>The project's quality levels and the pace frames are drawn at, so that what sets them can be tested.</summary>
    internal interface IGameQuality
    {
        const int NO_CAP = -1;

        /// <summary>The levels the platform has, by name.</summary>
        string[] GetLevels();

        string Level { get; }

        /// <summary>Changes the level, Unity setting how many refreshes a frame waits for to the level's own.</summary>
        void SetLevel(string level);

        /// <summary>How many of the display's refreshes a frame waits for, zero leaving the cap to decide.</summary>
        int VSyncCount { get; }

        void SetVSyncCount(int count);

        /// <summary>The most frames a second, or <see cref="NO_CAP" />.</summary>
        void SetCap(int framesASecond);
    }

    internal sealed class UnityGameQuality : IGameQuality
    {
#if UNITY_EDITOR
        // The editor holds every level, a player only its own platform's.
        string[] IGameQuality.GetLevels()
        {
            NamedBuildTarget target = NamedBuildTarget.FromBuildTargetGroup(BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget));
            int[]            places = QualitySettings.GetActiveQualityLevelsForPlatform(target.TargetName);
            string[]         every  = QualitySettings.names;
            string[]         levels = new string[places.Length];

            for (int i = 0; i < places.Length; i++)
            {
                levels[i] = every[places[i]];
            }

            return levels;
        }
#else
        string[] IGameQuality.GetLevels() => QualitySettings.names;
#endif

        string IGameQuality.Level => QualitySettings.names[QualitySettings.GetQualityLevel()];

        void IGameQuality.SetLevel(string level)
        {
            QualitySettings.SetQualityLevel(Array.IndexOf(QualitySettings.names, level), true);
        }

        int IGameQuality.VSyncCount => QualitySettings.vSyncCount;

        void IGameQuality.SetVSyncCount(int count) => QualitySettings.vSyncCount = count;

        void IGameQuality.SetCap(int framesASecond) => Application.targetFrameRate = framesASecond;
    }
}
