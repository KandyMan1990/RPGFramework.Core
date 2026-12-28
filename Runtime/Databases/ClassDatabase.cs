using System;
using System.Threading.Tasks;
using RPGFramework.Core.StreamingAssets;

namespace RPGFramework.Core.Databases
{
    /// <summary>The game's classes, by the hash of the name each character's entry gives.</summary>
    internal interface IClassDatabase
    {
        bool TryGetDefinition(ulong name, out ClassDefinition definition);
    }

    /// <summary>Reads the classes' file into the class database, once, as Core starts and before the game's own start-up.</summary>
    internal interface IClassDatabaseLoader
    {
        Task LoadAsync();
    }

    /// <summary>
    /// The classes a class file holds, none until it is loaded. Kept for the life of the game, as a script giving
    /// experience cannot wait for a file.
    /// </summary>
    internal sealed class ClassDatabase : IClassDatabase, IClassDatabaseLoader
    {
        private readonly IStreamingAssetLoader m_StreamingAssets;
        private readonly string                m_Location;

        private ClassDefinition[] m_Classes;

        internal ClassDatabase(IStreamingAssetLoader streamingAssets, string location)
        {
            m_StreamingAssets = streamingAssets;
            m_Location        = location;
            m_Classes         = Array.Empty<ClassDefinition>();
        }

        bool IClassDatabase.TryGetDefinition(ulong name, out ClassDefinition definition)
        {
            for (int i = 0; i < m_Classes.Length; i++)
            {
                if (m_Classes[i].Name == name)
                {
                    definition = m_Classes[i];
                    return true;
                }
            }

            definition = null;
            return false;
        }

        async Task IClassDatabaseLoader.LoadAsync()
        {
            byte[] file = await m_StreamingAssets.LoadAsync(m_Location);

            if (file == null)
            {
                return;
            }

            m_Classes = ClassFile.Read(file);
        }
    }
}
