namespace RPGFramework.Core.Databases
{
    /// <summary>The spells and effects a spell file holds.</summary>
    internal sealed class SpellDatabase : ISpellDatabase
    {
        private readonly string[]          m_SheetNames;
        private readonly SpellDefinition[] m_Spells;
        private readonly DeclaredEffects   m_Effects;

        internal SpellDatabase(string[] sheetNames, SpellDefinition[] spells, DeclaredEffects effects)
        {
            m_SheetNames = sheetNames;
            m_Spells     = spells;
            m_Effects    = effects;
        }

        string[] ISpellDatabase.SheetNames => m_SheetNames;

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
