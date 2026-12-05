using RPGFramework.Core.Items;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// What Core's own effects read from an item's two arguments, which a database must declare them with: its
    /// inspector's Add Core's Effects declares them, or corrects them, keeping their sounds, and an export refuses any
    /// other declaration, as Core's code reads them so whatever the database says.
    /// </summary>
    [NoAutoStaticsCleanup]
    internal static class CoreItemEffectDeclarations
    {
        internal const string AMOUNT   = "Amount";
        internal const string PERCENT  = "Percent";
        internal const string SHARE    = "Share";
        internal const string OF       = "Of";
        internal const string ANYWHERE = "Anywhere";

        private static readonly CoreItemEffectDeclaration[] m_Declarations =
        {
            new CoreItemEffectDeclaration(CoreItemEffects.HEAL, AMOUNT, EffectArgumentKind.Number, PERCENT, EffectArgumentKind.Number),
            new CoreItemEffectDeclaration(CoreItemEffects.REVIVE, SHARE, EffectArgumentKind.Number, OF, EffectArgumentKind.Number),
            new CoreItemEffectDeclaration(CoreItemEffects.CAMP, ANYWHERE, EffectArgumentKind.Toggle, string.Empty, EffectArgumentKind.None)
        };

        /// <summary>Core's declaration of the effect of this name; null for a name not Core's.</summary>
        internal static CoreItemEffectDeclaration Find(string name)
        {
            for (int i = 0; i < m_Declarations.Length; i++)
            {
                if (m_Declarations[i].Name == name)
                {
                    return m_Declarations[i];
                }
            }

            return null;
        }

        /// <summary>Whether the database declares the effect as Core reads it.</summary>
        internal static bool Matches(EffectEntry effect, CoreItemEffectDeclaration declaration)
        {
            return Matches(effect.First, declaration.FirstLabel, declaration.FirstKind) && Matches(effect.Second, declaration.SecondLabel, declaration.SecondKind);
        }

        /// <summary>Declares each of Core's effects the database lacks, and corrects what each reads, keeping its sound.</summary>
        internal static void AddTo(SerializedObject database)
        {
            SerializedProperty effects = database.FindProperty(ItemDatabaseAsset.EFFECTS);

            for (int i = 0; i < m_Declarations.Length; i++)
            {
                CoreItemEffectDeclaration declaration = m_Declarations[i];
                SerializedProperty        effect      = FindOrAdd(effects, declaration.Name);

                Declare(effect.FindPropertyRelative(EffectEntry.FIRST), declaration.FirstLabel, declaration.FirstKind);
                Declare(effect.FindPropertyRelative(EffectEntry.SECOND), declaration.SecondLabel, declaration.SecondKind);
            }

            database.ApplyModifiedProperties();
        }

        /// <summary>What Core's effect of this name reads, written for a problem: "Amount, a number, and Percent, a number".</summary>
        internal static string Describe(CoreItemEffectDeclaration declaration)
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
                default:
                    return "nothing";
            }
        }

        // A label is shown only for an argument the effect reads, so one left behind on an unread argument is no matter.
        private static bool Matches(EffectArgumentDeclaration declared, string label, EffectArgumentKind kind)
        {
            return declared.Kind == kind && (kind == EffectArgumentKind.None || declared.Label == label);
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
    internal sealed class CoreItemEffectDeclaration
    {
        private readonly string             m_Name;
        private readonly string             m_FirstLabel;
        private readonly EffectArgumentKind m_FirstKind;
        private readonly string             m_SecondLabel;
        private readonly EffectArgumentKind m_SecondKind;

        internal CoreItemEffectDeclaration(string name, string firstLabel, EffectArgumentKind firstKind, string secondLabel, EffectArgumentKind secondKind)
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
