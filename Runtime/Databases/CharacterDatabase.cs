using System;
using System.Threading.Tasks;
using RPGFramework.Core.StreamingAssets;

namespace RPGFramework.Core.Databases
{
    /// <summary>Reads the characters' file into the character database, once, as Core starts and before the game's own start-up.</summary>
    internal interface ICharacterDatabaseLoader
    {
        Task LoadAsync();
    }

    /// <summary>
    /// The characters a character file holds, none until it is loaded. Kept for the life of the game, as a message putting in
    /// a name and a level worked out from a class cannot wait for a file; their portraits are not.
    /// </summary>
    internal sealed class CharacterDatabase : ICharacterDatabase, ICharacterDatabaseLoader
    {
        private readonly IStreamingAssetLoader m_StreamingAssets;
        private readonly string                m_Location;
        private readonly CharacterPortraits    m_Portraits;

        private CharacterDefinition[] m_Characters;

        internal CharacterDatabase(IStreamingAssetLoader streamingAssets, string location, CharacterPortraits portraits)
        {
            m_StreamingAssets = streamingAssets;
            m_Location        = location;
            m_Portraits       = portraits;
            m_Characters      = Array.Empty<CharacterDefinition>();
        }

        bool ICharacterDatabase.TryGetDefinition(ulong character, out CharacterDefinition definition)
        {
            for (int i = 0; i < m_Characters.Length; i++)
            {
                if (m_Characters[i].Character == character)
                {
                    definition = m_Characters[i];
                    return true;
                }
            }

            definition = null;
            return false;
        }

        async Task ICharacterDatabaseLoader.LoadAsync()
        {
            byte[] file = await m_StreamingAssets.LoadAsync(m_Location);

            if (file == null)
            {
                return;
            }

            m_Characters = CharacterFile.Read(file, m_Portraits);
        }
    }
}
