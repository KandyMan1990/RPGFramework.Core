using RPGFramework.Audio.Editor;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>A new song, sound or collection for a provider's list, made by Audio's editor.</summary>
    internal sealed class AudioAssetFactory : IListedAssetFactory
    {
        private const string EXTENSION = ".asset";

        private readonly ScriptableObject m_Provider;
        private readonly IAudioAssetLists m_Lists;
        private readonly string           m_Folder;
        private readonly string[]         m_NewNames;

        /// <param name="provider">The music or SFX asset provider whose list it adds to.</param>
        /// <param name="lists">Audio's editor, which makes the asset.</param>
        /// <param name="folder">Where a new asset goes when the list has none to put it beside.</param>
        /// <param name="newNames">What each of the provider's kinds is named when new.</param>
        internal AudioAssetFactory(ScriptableObject provider, IAudioAssetLists lists, string folder, string[] newNames)
        {
            m_Provider = provider;
            m_Lists    = lists;
            m_Folder   = folder;
            m_NewNames = newNames;
        }

        string[] IListedAssetFactory.Kinds => m_Lists.AssetKinds(m_Provider);

        string IListedAssetFactory.Folder => m_Folder;

        string IListedAssetFactory.Extension(int kind) => EXTENSION;

        string IListedAssetFactory.NewName(int kind) => m_NewNames[kind];

        Object IListedAssetFactory.Create(int kind, string path) => m_Lists.CreateAsset(m_Provider, kind, path);
    }
}
