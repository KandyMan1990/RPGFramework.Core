using System;
using RPGFramework.Core.Editor;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A project holding the given assets at the given paths, which creates none.</summary>
    internal sealed class FakeProjectAssets : IProjectAssets
    {
        private readonly string[] m_Paths;
        private readonly Object[] m_Assets;

        internal FakeProjectAssets(string[] paths, Object[] assets)
        {
            m_Paths  = paths;
            m_Assets = assets;
        }

        string[] IProjectAssets.PathsOf(Type type) => m_Paths;

        Object IProjectAssets.Load(string path, Type type) => m_Assets[Array.IndexOf(m_Paths, path)];

        void IProjectAssets.Create(Type type, string title)
        {
        }
    }
}
