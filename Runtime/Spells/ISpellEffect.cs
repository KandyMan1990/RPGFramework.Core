using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;

namespace RPGFramework.Core.Spells
{
    /// <summary>
    /// What casting a spell does: the game's code for one of the effects its spell database declares, held by the hash of
    /// the effect's name in its <see cref="ISpellEffectDatabase" />. It is told who casts it, by roster record, as a heal
    /// that grows with its caster reads them; a spell's two arguments tell it how much, or what
    /// (<see cref="SpellDefinition.FirstArgument" />), so one effect serves every spell that does the same thing.
    /// </summary>
    public interface ISpellEffect
    {
        /// <summary>Whether the spell can be cast now, beyond where its database allows it: a revive while a seal forbids it.</summary>
        bool CanCast(SpellDefinition spell);

        /// <summary>Whether the caster in this roster record casting the spell on the member in that one would change anything.</summary>
        bool Changes(SpellDefinition spell, int caster, int record);

        /// <summary>
        /// Casts the spell on the member in this roster record, or on no one, -1, for a spell whose target is
        /// <see cref="ItemTarget.None" />. Returns what came of it: <c>default</c> where the spell's own arguments say it all.
        /// </summary>
        EffectResult Cast(SpellDefinition spell, int caster, int record);
    }
}
