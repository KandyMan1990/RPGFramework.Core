using RPGFramework.Core.Databases;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;

namespace RPGFramework.Core.Levels
{
    /// <summary>
    /// How much experience each level takes. Core binds one that reads the class each character's entry names, from the
    /// Class Database; a game working its levels out some other way binds its own in its global installer.
    /// </summary>
    public interface ILevelProvider
    {
        /// <summary>The last level the member in this roster record can reach; 0 for one who gains none.</summary>
        int GetLastLevel(int record);

        /// <summary>
        /// All the experience it takes the member to be at a level, from the first: 0 at level 1, and never less for a
        /// higher level. Asked for no level past the last.
        /// </summary>
        uint GetExperienceAt(int record, int level);
    }

    /// <summary>The levels of each member's class. A character with no class, or a record no one wears, gains none.</summary>
    internal sealed class ClassLevelProvider : ILevelProvider
    {
        private readonly IPartyStore        m_Party;
        private readonly ICharacterDatabase m_Characters;
        private readonly IClassDatabase     m_Classes;

        public ClassLevelProvider(IPartyStore party, ICharacterDatabase characters, IClassDatabase classes)
        {
            m_Party      = party;
            m_Characters = characters;
            m_Classes    = classes;
        }

        int ILevelProvider.GetLastLevel(int record) => TryGetClass(record, out ClassDefinition definition) ? definition.LastLevel : 0;

        uint ILevelProvider.GetExperienceAt(int record, int level) => TryGetClass(record, out ClassDefinition definition) ? definition.GetExperienceAt(level) : 0;

        private bool TryGetClass(int record, out ClassDefinition definition)
        {
            if (m_Characters.TryGetDefinition(m_Party.GetCharacter(record), out CharacterDefinition character))
            {
                return m_Classes.TryGetDefinition(Fnv1a64.Hash(character.Class), out definition);
            }

            definition = null;
            return false;
        }
    }
}
