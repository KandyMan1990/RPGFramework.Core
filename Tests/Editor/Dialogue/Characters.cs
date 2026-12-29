using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>
    /// A game's characters, exported and read as Core reads them: Knight and Mage, each with a name for the player to read,
    /// and Shadow, who has none.
    /// </summary>
    internal sealed class Characters
    {
        internal const string KNIGHT = "Knight";
        internal const string MAGE   = "Mage";
        internal const string SHADOW = "Shadow";

        internal const string KNIGHTS_KEY = "Characters/Knight";
        internal const string MAGES_KEY   = "Wizards/Mage";

        private readonly CharacterDatabaseAsset m_Asset;

        internal Characters()
        {
            m_Asset = CharacterAuthoring.Empty();

            CharacterAuthoring.Add(m_Asset, KNIGHT, KNIGHTS_KEY,  string.Empty, null);
            CharacterAuthoring.Add(m_Asset, MAGE,   MAGES_KEY,    string.Empty, null);
            CharacterAuthoring.Add(m_Asset, SHADOW, string.Empty, string.Empty, null);

            Database = CharacterAuthoring.Load(m_Asset);
        }

        internal ICharacterDatabase Database { get; }

        /// <summary>Those with a name for the player to read.</summary>
        internal CharacterEntry[] Named => new[] { m_Asset.Characters[0], m_Asset.Characters[1] };

        internal void Destroy()
        {
            UnityEngine.Object.DestroyImmediate(m_Asset);
        }
    }
}
