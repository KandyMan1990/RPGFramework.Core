using RPGFramework.Audio.Editor;
using RPGFramework.Audio.Music;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The Music and Sound Effects tabs' provider: its tools, then its songs or sounds master–detail — Play on each row,
    /// Stop on the toolbar, Add making one beside the others, and the chosen one's own inspector beside the list.
    /// </summary>
    internal static class AudioListInspector
    {
        private const string MUSIC_FOLDER  = "Assets/RPG Framework/Music";
        private const string SOUND_FOLDER  = "Assets/RPG Framework/Sound Effects";
        private const string PLAY          = "Play";
        private const string PLAY_TOOLTIP  = "Hear it in the editor, every stem; a song plays round its loop until Stop";
        private const string STOP          = "Stop";
        private const string STOP_TOOLTIP  = "Stop what Play started";

        private const string NEW_SONG       = "NewSong";
        private const string NEW_SOUND      = "NewSound";
        private const string NEW_COLLECTION = "NewSoundCollection";

        internal static VisualElement Create(Object asset)
        {
            ScriptableObject provider = (ScriptableObject)asset;
            IAudioAssetLists lists    = new AudioAssetLists();
            SerializedObject owner    = new SerializedObject(provider);
            bool             music    = provider as MusicAssetProvider != null;

            string[]            names   = music ? new[] { NEW_SONG } : new[] { NEW_SOUND, NEW_COLLECTION };
            IListedAssetFactory factory = new AudioAssetFactory(provider, lists, music ? MUSIC_FOLDER : SOUND_FOLDER, names);
            ListedAssets        assets  = new ListedAssets(owner, lists.ListPath(provider), string.Empty, factory);
            EntryListView       view    = new EntryListView(assets, new SystemClipboard(), new ConfirmDialog());

            view.AddRowButton(PLAY, PLAY_TOOLTIP, index => Play(lists, assets.AssetAt(index)));
            view.AddToolbarButton(STOP, STOP_TOOLTIP, lists.Stop);

            VisualElement root = DatabaseInspector.Around(owner, view);

            root.Insert(0, lists.CreateTools(provider));

            return root;
        }

        private static void Play(IAudioAssetLists lists, Object asset)
        {
            ScriptableObject playable = asset as ScriptableObject;

            if (playable != null)
            {
                lists.Play(playable);
            }
        }
    }
}
