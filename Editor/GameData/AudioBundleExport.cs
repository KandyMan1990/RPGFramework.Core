using System;
using RPGFramework.Audio.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The bundles the project's one music or SFX asset provider's assets are read from. A project that has never built
    /// them plays its audio from the provider, and has nothing to export.
    /// </summary>
    internal sealed class AudioBundleExport
    {
        private readonly Type             m_ProviderType;
        private readonly string           m_Title;
        private readonly IAudioAssetLists m_Lists;
        private readonly IProjectAssets   m_Assets;

        internal AudioBundleExport(Type providerType, string title)
        {
            m_ProviderType = providerType;
            m_Title        = title;
            m_Lists        = new AudioAssetLists();
            m_Assets       = new ProjectAssets();
        }

        internal string[] Problems
        {
            get
            {
                string[]         paths    = m_Assets.PathsOf(m_ProviderType);
                ScriptableObject provider = Bundled(paths);

                if (provider == null)
                {
                    return Array.Empty<string>();
                }

                if (paths.Length > 1)
                {
                    return new[] { $"{paths.Length} {m_Title}s in the project ({string.Join(", ", paths)}), and its bundles hold one's" };
                }

                return m_Lists.BundleProblems(provider);
            }
        }

        internal bool IsExported
        {
            get
            {
                string[]         paths    = m_Assets.PathsOf(m_ProviderType);
                ScriptableObject provider = Bundled(paths);

                return provider == null || (paths.Length == 1 && m_Lists.AreBundlesCurrent(provider));
            }
        }

        internal void Export(bool rebuild)
        {
            string[]         paths    = m_Assets.PathsOf(m_ProviderType);
            ScriptableObject provider = Bundled(paths);

            if (provider != null && paths.Length == 1)
            {
                m_Lists.BuildBundles(provider, EditorUserBuildSettings.activeBuildTarget, rebuild);
            }
        }

        /// <summary>For a player build: the bundles built for its platform, once nothing stops them.</summary>
        /// <returns>The problems that refuse the build; empty when nothing does.</returns>
        internal string[] BuildForPlayer(BuildTarget platform, bool rebuild)
        {
            string[] problems = Problems;

            if (problems.Length > 0)
            {
                return problems;
            }

            string[]         paths    = m_Assets.PathsOf(m_ProviderType);
            ScriptableObject provider = Bundled(paths);

            if (provider != null)
            {
                m_Lists.BuildBundles(provider, platform, rebuild);
            }

            return Array.Empty<string>();
        }

        // The first provider, when the project reads its kind from bundles; null when it has none, or no bundles.
        private ScriptableObject Bundled(string[] paths)
        {
            if (paths.Length == 0)
            {
                return null;
            }

            ScriptableObject provider = m_Assets.Load(paths[0], m_ProviderType) as ScriptableObject;

            return provider != null && m_Lists.HasBundles(provider) ? provider : null;
        }
    }
}
