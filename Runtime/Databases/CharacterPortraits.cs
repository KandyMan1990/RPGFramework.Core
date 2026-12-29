using System;
using System.Threading.Tasks;
using RPGFramework.Core.StreamingAssets;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// The characters' portraits, which only a screen showing them keeps in memory: the menu module holds them while it is
    /// open. A module of a game's own that shows <see cref="CharacterDefinition.Portrait" /> holds them itself.
    /// </summary>
    public interface ICharacterPortraitLoader
    {
        /// <summary>Holds the portraits, reading them from the characters' file unless something else already does.</summary>
        Task LoadAsync();

        /// <summary>Lets the portraits go, once for each load; the last to do so destroys them.</summary>
        void Release();
    }

    /// <summary>The portraits the characters' file holds, counted by who holds them; destroyed too as the game ends.</summary>
    internal sealed class CharacterPortraits : ICharacterPortraitLoader, IDisposable
    {
        private readonly IStreamingAssetLoader m_StreamingAssets;
        private readonly string                m_Location;

        private int           m_Holders;
        private Task          m_Loading;
        private DeclaredIcons m_Portraits;

        internal CharacterPortraits(IStreamingAssetLoader streamingAssets, string location)
        {
            m_StreamingAssets = streamingAssets;
            m_Location        = location;
            m_Holders         = 0;
            m_Loading         = Task.CompletedTask;
            m_Portraits       = null;
        }

        /// <summary>The character's portrait; null for one with none, and while nothing holds them.</summary>
        internal Sprite GetPortrait(ulong character) => m_Portraits?.GetIcon(character);

        Task ICharacterPortraitLoader.LoadAsync()
        {
            m_Holders++;

            if (m_Holders == 1)
            {
                m_Loading = LoadAsync();
            }

            return m_Loading;
        }

        void ICharacterPortraitLoader.Release()
        {
            m_Holders--;

            if (m_Holders == 0)
            {
                Destroy();
            }
        }

        void IDisposable.Dispose()
        {
            Destroy();
        }

        private async Task LoadAsync()
        {
            byte[] file = await m_StreamingAssets.LoadAsync(m_Location);

            // Let go of while it was read, or let go of and loaded again, or a game with no characters.
            if (m_Holders == 0 || m_Portraits != null || file == null)
            {
                return;
            }

            m_Portraits = CharacterFile.ReadPortraits(file);
        }

        private void Destroy()
        {
            m_Portraits?.DestroyIcons();
            m_Portraits = null;
        }
    }
}
