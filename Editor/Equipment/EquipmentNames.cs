using System;
using System.Collections.Generic;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The pieces of equipment and the slots a picker can name, for anything that stores a piece's name hash or names a slot.</summary>
    public interface IEquipmentNames
    {
        /// <summary>Every piece in the project's equipment database, each once, sorted.</summary>
        IReadOnlyList<string> Names { get; }

        /// <summary>Every slot the project's equipment database declares, each once, in its order.</summary>
        IReadOnlyList<string> Slots { get; }
    }

    /// <summary><see cref="IEquipmentNames" /> read from the project's equipment database as it is made.</summary>
    public sealed class EquipmentNames : IEquipmentNames
    {
        private readonly List<string> m_Names;
        private readonly List<string> m_Slots;

        public EquipmentNames()
        {
            m_Names = new List<string>();
            m_Slots = new List<string>();

            string[] paths = EquipmentExport.ProjectDatabasePaths();

            for (int i = 0; i < paths.Length; i++)
            {
                EquipmentDatabaseAsset database = AssetDatabase.LoadAssetAtPath<EquipmentDatabaseAsset>(paths[i]);

                if (database == null)
                {
                    continue;
                }

                IReadOnlyList<EquipSlotEntry> slots  = database.Slots;
                IReadOnlyList<EquipmentEntry> pieces = database.Pieces;

                for (int j = 0; j < slots.Count; j++)
                {
                    AddOnce(m_Slots, slots[j].Name);
                }

                for (int j = 0; j < pieces.Count; j++)
                {
                    AddOnce(m_Names, pieces[j].Name);
                }
            }

            m_Names.Sort(StringComparer.Ordinal);
        }

        IReadOnlyList<string> IEquipmentNames.Names => m_Names;

        IReadOnlyList<string> IEquipmentNames.Slots => m_Slots;

        private static void AddOnce(List<string> names, string name)
        {
            if (!string.IsNullOrEmpty(name) && !names.Contains(name))
            {
                names.Add(name);
            }
        }
    }
}
