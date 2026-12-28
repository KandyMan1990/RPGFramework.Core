using Unity.Scripting.LifecycleManagement;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The statuses most games have, which a database's inspector adds with Add the Usual Statuses: each an entry like any
    /// other, for the game to change or delete, given its icon and its name's key by the author.
    /// </summary>
    [NoAutoStaticsCleanup]
    internal static class UsualStatuses
    {
        internal const string POISON  = "Poison";
        internal const string BLIND   = "Blind";
        internal const string SILENCE = "Silence";
        internal const string PETRIFY = "Petrify";
        internal const string ZOMBIE  = "Zombie";
        internal const string BERSERK = "Berserk";

        private static readonly UsualStatus[] m_All =
        {
            new UsualStatus(POISON,  false, false, false),
            new UsualStatus(BLIND,   false, false, false),
            new UsualStatus(SILENCE, false, false, true),
            new UsualStatus(PETRIFY, false, false, true),
            new UsualStatus(ZOMBIE,  false, true,  false),
            new UsualStatus(BERSERK, true,  false, false)
        };

        /// <summary>Adds each of them the database lacks, after its own; one it has under that name stays as it is.</summary>
        internal static void AddTo(SerializedObject database)
        {
            SerializedProperty statuses = database.FindProperty(StatusDatabaseAsset.STATUSES);

            for (int i = 0; i < m_All.Length; i++)
            {
                if (!Holds(statuses, m_All[i].Name))
                {
                    Add(statuses, m_All[i]);
                }
            }

            database.ApplyModifiedProperties();
        }

        private static bool Holds(SerializedProperty statuses, string name)
        {
            for (int i = 0; i < statuses.arraySize; i++)
            {
                if (statuses.GetArrayElementAtIndex(i).FindPropertyRelative(StatusEntry.NAME).stringValue == name)
                {
                    return true;
                }
            }

            return false;
        }

        private static void Add(SerializedProperty statuses, UsualStatus usual)
        {
            int index = statuses.arraySize;

            // Inserting copies the last element, so everything it holds is written over.
            statuses.InsertArrayElementAtIndex(index);

            SerializedProperty added = statuses.GetArrayElementAtIndex(index);

            added.boxedValue = new StatusEntry();
            added.FindPropertyRelative(StatusEntry.NAME).stringValue               = usual.Name;
            added.FindPropertyRelative(StatusEntry.ENDS_WITH_THE_BATTLE).boolValue = usual.EndsWithTheBattle;
            added.FindPropertyRelative(StatusEntry.REFUSES_HEALING).boolValue      = usual.RefusesHealing;
            added.FindPropertyRelative(StatusEntry.STOPS_CASTING).boolValue        = usual.StopsCasting;
        }

        private sealed class UsualStatus
        {
            private readonly string m_Name;
            private readonly bool   m_EndsWithTheBattle;
            private readonly bool   m_RefusesHealing;
            private readonly bool   m_StopsCasting;

            internal UsualStatus(string name, bool endsWithTheBattle, bool refusesHealing, bool stopsCasting)
            {
                m_Name              = name;
                m_EndsWithTheBattle = endsWithTheBattle;
                m_RefusesHealing    = refusesHealing;
                m_StopsCasting      = stopsCasting;
            }

            internal string Name => m_Name;

            internal bool EndsWithTheBattle => m_EndsWithTheBattle;

            internal bool RefusesHealing => m_RefusesHealing;

            internal bool StopsCasting => m_StopsCasting;
        }
    }
}
