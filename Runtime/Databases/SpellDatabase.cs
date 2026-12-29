namespace RPGFramework.Core.Databases
{
    /// <summary>The spells and effects a spell file holds.</summary>
    internal sealed class SpellDatabase : ISpellDatabase
    {
        private readonly ulong[]           m_Sheets;
        private readonly SpellDefinition[] m_Spells;
        private readonly DeclaredEffects   m_Effects;

        internal SpellDatabase(ulong[] sheets, SpellDefinition[] spells, DeclaredEffects effects)
        {
            m_Sheets  = sheets;
            m_Spells  = spells;
            m_Effects = effects;
        }

        ulong[] ISpellDatabase.Sheets => m_Sheets;

        bool ISpellDatabase.TryGetDefinition(ulong spell, out SpellDefinition definition)
        {
            for (int i = 0; i < m_Spells.Length; i++)
            {
                if (m_Spells[i].Spell == spell)
                {
                    definition = m_Spells[i];
                    return true;
                }
            }

            definition = null;
            return false;
        }

        ulong ISpellDatabase.GetEffectSound(ulong effect)
        {
            return m_Effects.GetSound(effect);
        }
    }
}
