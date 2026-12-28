using System.Collections.Generic;
using RPGFramework.Core.Items;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// What Core's own effects read from an item's or a spell's two arguments, which a database must declare them with:
    /// its inspector's Add Core's Effects declares them, or corrects them, keeping their sounds, and an export refuses any
    /// other declaration, as Core's code reads them so whatever the database says. An item database has all four; a
    /// spell database the heal, the revive and the cure, a camp being an item's alone.
    /// </summary>
    [NoAutoStaticsCleanup]
    internal static class CoreEffectDeclarations
    {
        internal const string AMOUNT   = "Amount";
        internal const string PERCENT  = "Percent";
        internal const string SHARE    = "Share";
        internal const string OF       = "Of";
        internal const string ANYWHERE = "Anywhere";
        internal const string STATUS   = "Status";

        private static readonly CoreEffectDeclaration m_Heal   = new CoreEffectDeclaration(CoreItemEffects.HEAL, AMOUNT, EffectArgumentKind.Number, PERCENT, EffectArgumentKind.Number);
        private static readonly CoreEffectDeclaration m_Revive = new CoreEffectDeclaration(CoreItemEffects.REVIVE, SHARE, EffectArgumentKind.Number, OF, EffectArgumentKind.Number);
        private static readonly CoreEffectDeclaration m_Camp   = new CoreEffectDeclaration(CoreItemEffects.CAMP, ANYWHERE, EffectArgumentKind.Toggle, string.Empty, EffectArgumentKind.None);
        private static readonly CoreEffectDeclaration m_Cure   = new CoreEffectDeclaration(CoreItemEffects.CURE, STATUS, EffectArgumentKind.Status, string.Empty, EffectArgumentKind.None);

        private static readonly CoreEffectDeclaration[] m_Items  = { m_Heal, m_Revive, m_Camp, m_Cure };
        private static readonly CoreEffectDeclaration[] m_Spells = { m_Heal, m_Revive, m_Cure };

        /// <summary>The effects Core has code for when an item names them.</summary>
        internal static IReadOnlyList<CoreEffectDeclaration> Items => m_Items;

        /// <summary>The effects Core has code for when a spell names them.</summary>
        internal static IReadOnlyList<CoreEffectDeclaration> Spells => m_Spells;

        /// <summary>Each of these effects declared with one of Core's names, but not as Core's code reads it.</summary>
        internal static void AddDeclarationProblems(List<string> problems, IReadOnlyList<EffectEntry> effects, IReadOnlyList<CoreEffectDeclaration> declarations)
        {
            for (int i = 0; i < effects.Count; i++)
            {
                string                name = effects[i].Name;
                CoreEffectDeclaration core = Find(declarations, name);

                if (core != null && !Matches(effects[i], core))
                {
                    string reads = Describe(core);

                    problems.Add($"{name} is Core's effect, which reads {reads}: Add Core's Effects declares it so");
                }
            }
        }

        /// <summary>
        /// What is wrong with the arguments of an entry naming Core's heal or revive: Core's code reads them as they are,
        /// so a number that would heal backwards, or share out of nothing, is refused here rather than checked as the item
        /// is used or the spell cast.
        /// </summary>
        internal static void AddArgumentProblems(List<string> problems, IUsableEntry entry)
        {
            long first  = entry.FirstArgument.Number;
            long second = entry.SecondArgument.Number;

            switch (entry.Effect)
            {
                case CoreItemEffects.HEAL:
                    if (first < 0 || second < 0)
                    {
                        problems.Add($"{entry.Name}'s {AMOUNT} and {PERCENT} cannot be below 0");
                    }
                    else if (first == 0 && second == 0)
                    {
                        problems.Add($"{entry.Name} heals nothing: give it an {AMOUNT}, a {PERCENT} or both");
                    }

                    break;
                case CoreItemEffects.REVIVE:
                    if (second <= 0)
                    {
                        problems.Add($"{entry.Name}'s {OF} must be above 0: 8 for a {SHARE} of 1 to revive with an eighth");
                    }
                    else if (first < 0)
                    {
                        problems.Add($"{entry.Name}'s {SHARE} cannot be below 0");
                    }

                    break;
            }
        }

        /// <summary>Declares each of these effects the database lacks, and corrects what each reads, keeping its sound.</summary>
        internal static void AddTo(SerializedObject database, string effectList, IReadOnlyList<CoreEffectDeclaration> declarations)
        {
            SerializedProperty effects = database.FindProperty(effectList);

            for (int i = 0; i < declarations.Count; i++)
            {
                CoreEffectDeclaration declaration = declarations[i];
                SerializedProperty    effect      = FindOrAdd(effects, declaration.Name);

                Declare(effect.FindPropertyRelative(EffectEntry.FIRST), declaration.FirstLabel, declaration.FirstKind);
                Declare(effect.FindPropertyRelative(EffectEntry.SECOND), declaration.SecondLabel, declaration.SecondKind);
            }

            database.ApplyModifiedProperties();
        }

        private static CoreEffectDeclaration Find(IReadOnlyList<CoreEffectDeclaration> declarations, string name)
        {
            for (int i = 0; i < declarations.Count; i++)
            {
                if (declarations[i].Name == name)
                {
                    return declarations[i];
                }
            }

            return null;
        }

        private static bool Matches(EffectEntry effect, CoreEffectDeclaration declaration)
        {
            return Matches(effect.First, declaration.FirstLabel, declaration.FirstKind) && Matches(effect.Second, declaration.SecondLabel, declaration.SecondKind);
        }

        // A label is shown only for an argument the effect reads, so one left behind on an unread argument is no matter.
        private static bool Matches(EffectArgumentDeclaration declared, string label, EffectArgumentKind kind)
        {
            return declared.Kind == kind && (kind == EffectArgumentKind.None || declared.Label == label);
        }

        // "Amount, a number, and Percent, a number".
        private static string Describe(CoreEffectDeclaration declaration)
        {
            string first  = Describe(declaration.FirstLabel, declaration.FirstKind);
            string second = Describe(declaration.SecondLabel, declaration.SecondKind);

            return declaration.SecondKind == EffectArgumentKind.None ? first : $"{first}, and {second}";
        }

        private static string Describe(string label, EffectArgumentKind kind)
        {
            switch (kind)
            {
                case EffectArgumentKind.Number:
                    return $"{label}, a number";
                case EffectArgumentKind.Name:
                    return $"{label}, a name";
                case EffectArgumentKind.Toggle:
                    return $"{label}, a yes or no";
                case EffectArgumentKind.Status:
                    return $"{label}, a status";
                default:
                    return "nothing";
            }
        }

        private static SerializedProperty FindOrAdd(SerializedProperty effects, string name)
        {
            for (int i = 0; i < effects.arraySize; i++)
            {
                SerializedProperty effect = effects.GetArrayElementAtIndex(i);

                if (effect.FindPropertyRelative(EffectEntry.NAME).stringValue == name)
                {
                    return effect;
                }
            }

            int index = effects.arraySize;

            // Inserting copies the last element, sound and all.
            effects.InsertArrayElementAtIndex(index);

            SerializedProperty added = effects.GetArrayElementAtIndex(index);

            added.FindPropertyRelative(EffectEntry.NAME).stringValue = name;
            added.FindPropertyRelative(EffectEntry.SOUND).ulongValue = 0UL;

            return added;
        }

        private static void Declare(SerializedProperty declaration, string label, EffectArgumentKind kind)
        {
            declaration.FindPropertyRelative(EffectArgumentDeclaration.LABEL).stringValue = label;
            declaration.FindPropertyRelative(EffectArgumentDeclaration.KIND).intValue     = (int)kind;
        }
    }

    /// <summary>One of Core's effects as a database must declare it.</summary>
    internal sealed class CoreEffectDeclaration
    {
        private readonly string             m_Name;
        private readonly string             m_FirstLabel;
        private readonly EffectArgumentKind m_FirstKind;
        private readonly string             m_SecondLabel;
        private readonly EffectArgumentKind m_SecondKind;

        internal CoreEffectDeclaration(string name, string firstLabel, EffectArgumentKind firstKind, string secondLabel, EffectArgumentKind secondKind)
        {
            m_Name        = name;
            m_FirstLabel  = firstLabel;
            m_FirstKind   = firstKind;
            m_SecondLabel = secondLabel;
            m_SecondKind  = secondKind;
        }

        internal string Name => m_Name;

        internal string FirstLabel => m_FirstLabel;

        internal EffectArgumentKind FirstKind => m_FirstKind;

        internal string SecondLabel => m_SecondLabel;

        internal EffectArgumentKind SecondKind => m_SecondKind;
    }
}
