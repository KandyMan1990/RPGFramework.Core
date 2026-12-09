using System;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Hears a song or a sound by the name a picker shows, from the project's music and sound effect providers, through
    /// Audio's own preview: one at a time, a second Play stopping the first.
    /// </summary>
    public interface IAudioPreview
    {
        /// <summary>Plays the song a music provider lists by this name, round its loop until <see cref="Stop" />; nothing where none does.</summary>
        void PlayMusic(string name);

        /// <summary>Plays the sound a sound effect provider lists by this name, or a collection's first; nothing where none does.</summary>
        void PlaySound(string name);

        /// <summary>Stops what plays.</summary>
        void Stop();

        /// <summary>The picker with Play and Stop beside it.</summary>
        /// <param name="field">The picker, which grows to fill the row.</param>
        /// <param name="name">The name it shows when Play is pressed.</param>
        /// <param name="music">Whether it picks a song rather than a sound.</param>
        VisualElement WithPlay(VisualElement field, Func<string> name, bool music);
    }
}
