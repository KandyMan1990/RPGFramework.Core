using System;
using RPGFramework.Audio.Editor;
using RPGFramework.Audio.Music;
using RPGFramework.Audio.Sfx;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Editor
{
    /// <summary>Hears a song or a sound by its name, through Audio's editor, for a picker's Play.</summary>
    public sealed class AudioPreview : IAudioPreview
    {
        private const string PLAY         = "Play";
        private const string PLAY_TOOLTIP = "Hear it in the editor; a song plays round its loop until Stop";
        private const string STOP         = "Stop";
        private const string STOP_TOOLTIP = "Stop what Play started";

        private readonly IAudioAssetLists m_Lists;

        public AudioPreview()
        {
            m_Lists = new AudioAssetLists();
        }

        void IAudioPreview.PlayMusic(string name) => Play<MusicAssetProvider>(name);

        void IAudioPreview.PlaySound(string name) => Play<SfxAssetProvider>(name);

        void IAudioPreview.Stop() => m_Lists.Stop();

        VisualElement IAudioPreview.WithPlay(VisualElement field, Func<string> name, bool music)
        {
            VisualElement row = new VisualElement();

            row.style.flexDirection = FlexDirection.Row;
            field.style.flexGrow    = 1;
            field.style.flexShrink  = 1;

            row.Add(field);
            row.Add(new Button(() => PlayChosen(name(), music)) { text = PLAY, tooltip = PLAY_TOOLTIP });
            row.Add(new Button(m_Lists.Stop) { text = STOP, tooltip = STOP_TOOLTIP });

            return row;
        }

        private void PlayChosen(string name, bool music)
        {
            if (music)
            {
                Play<MusicAssetProvider>(name);
            }
            else
            {
                Play<SfxAssetProvider>(name);
            }
        }

        private void Play<T>(string name) where T : ScriptableObject
        {
            if (string.IsNullOrEmpty(name))
            {
                return;
            }

            string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).Name);

            for (int i = 0; i < guids.Length; i++)
            {
                T provider = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guids[i]));

                if (provider == null)
                {
                    continue;
                }

                SerializedProperty listed = new SerializedObject(provider).FindProperty(m_Lists.ListPath(provider));

                for (int j = 0; j < listed.arraySize; j++)
                {
                    Object asset = listed.GetArrayElementAtIndex(j).objectReferenceValue;

                    if (asset != null && asset.name == name)
                    {
                        m_Lists.Play((ScriptableObject)asset);

                        return;
                    }
                }
            }
        }
    }
}
