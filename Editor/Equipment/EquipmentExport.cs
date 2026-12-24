using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor.Dialogue;
using RPGFramework.Core.Memory;
using RPGFramework.Hashing;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Writes the project's equipment database to the file a player reads (<see cref="EquipmentFile" />), and tells
    /// whether the file on disk holds the database as it is now, which the build check refuses it for not doing.
    /// </summary>
    internal static class EquipmentExport
    {
        internal const string FILE_PATH = "Assets/StreamingAssets/" + EquipmentFile.FILE_NAME;
        internal const string TITLE     = "Equipment Database";

        /// <summary>What stands for the slot count of a project whose variable map declares no <c>Roster.Equipment</c>.</summary>
        internal const int NO_ROSTER_SLOTS = -1;

        /// <summary>The paths of the project's equipment databases, of which there should be one or none.</summary>
        internal static string[] ProjectDatabasePaths()
        {
            return DatabaseExport.ProjectDatabasePaths<EquipmentDatabaseAsset>();
        }

        /// <summary>What stops the database being exported in this project, checked against its characters and its variable map.</summary>
        internal static string[] ProjectProblems(EquipmentDatabaseAsset database)
        {
            return Problems(database, new CharacterNames(), RosterSlotsInProject(), new MenuTextValidator());
        }

        /// <summary>
        /// What stops the database being exported, its wearers checked against <paramref name="characters" /> and its slots
        /// against the <paramref name="rosterSlots" /> each record wears; empty when nothing does.
        /// </summary>
        internal static string[] Problems(EquipmentDatabaseAsset database, ICharacterNames characters, int rosterSlots, ISheetTexts texts)
        {
            List<string> problems = new List<string>();

            IReadOnlyList<KindEntry>      kinds  = database.Kinds;
            IReadOnlyList<EquipSlotEntry> slots  = database.Slots;
            IReadOnlyList<EquipmentEntry> pieces = database.Pieces;

            DatabaseExport.AddKindNameProblems(problems, kinds);

            // A database declaring no slots is a game without equipment, whatever the map holds.
            if (slots.Count > 0 && rosterSlots != NO_ROSTER_SLOTS && slots.Count != rosterSlots)
            {
                string equipment = VariablePath.Field(CoreVariables.ROSTER, CoreVariables.ROSTER_EQUIPMENT);

                problems.Add($"The database declares {slots.Count} slot(s), but the variable map's '{equipment}' holds {rosterSlots}: make them agree");
            }

            for (int i = 0; i < slots.Count; i++)
            {
                EquipSlotEntry slot = slots[i];

                if (!DatabaseExport.AddNameProblem(problems, "Slot", slot.Name, i, IndexOfSlot(slots, slot.Name)))
                {
                    continue;
                }

                DatabaseExport.AddKeyProblem(problems, slot.Name, "name key", slot.NameKey, texts);
                AddSlotKindProblems(problems, slot, kinds);
            }

            for (int i = 0; i < pieces.Count; i++)
            {
                EquipmentEntry piece = pieces[i];

                if (!DatabaseExport.AddNameProblem(problems, "Piece", piece.Name, i, IndexOfPiece(pieces, piece.Name)))
                {
                    continue;
                }

                if (string.IsNullOrEmpty(piece.Kind))
                {
                    problems.Add($"{piece.Name} has no kind");
                }
                else if (DatabaseExport.IndexOfKind(kinds, piece.Kind) < 0)
                {
                    problems.Add($"{piece.Name} is of kind '{piece.Kind}', which the database does not declare");
                }

                DatabaseExport.AddKeyProblem(problems, piece.Name, "name key", piece.NameKey, texts);
                DatabaseExport.AddDescriptionProblems(problems, piece.Name, piece.DescriptionKey, false, false, texts);
                AddWearerProblems(problems, piece, characters.Names);
            }

            return problems.ToArray();
        }

        /// <summary>
        /// How many slots each roster record wears in the project's variable map, <see cref="NO_ROSTER_SLOTS" /> when no map
        /// declares <c>Roster.Equipment</c>; the first map's, as a project holds one.
        /// </summary>
        internal static int RosterSlotsInProject()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(VariableMapAsset));

            for (int i = 0; i < guids.Length; i++)
            {
                IVariableMap map = AssetDatabase.LoadAssetAtPath<VariableMapAsset>(AssetDatabase.GUIDToAssetPath(guids[i]));

                if (map != null && map.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster) && roster.TryGetField(CoreVariables.ROSTER_EQUIPMENT, out VariableRecordField equipment, out int _))
                {
                    return equipment.Count;
                }
            }

            return NO_ROSTER_SLOTS;
        }

        /// <summary>
        /// Everything the file holds but the icons' pixels: the sheets, the kinds with where each icon came from, the slots
        /// and the pieces. Two files with the same description were written from the same database and icons.
        /// </summary>
        internal static byte[] Describe(EquipmentDatabaseAsset database, IIconEncoder icons, ISheetTexts texts)
        {
            IReadOnlyList<EquipSlotEntry> slots  = database.Slots;
            IReadOnlyList<EquipmentEntry> pieces = database.Pieces;

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteSheetNames(writer, SheetsOf(slots, pieces, texts));
            DatabaseExport.WriteKinds(writer, database.Kinds, icons);

            writer.Write((ushort)slots.Count);

            for (int i = 0; i < slots.Count; i++)
            {
                EquipSlotEntry slot = slots[i];

                writer.Write(Fnv1a64.Hash(slot.Name));
                writer.Write(DatabaseExport.HashOrNone(slot.NameKey));
                writer.Write(slot.CanBeEmpty);
                writer.Write(slot.Sound);
                WriteHashes(writer, slot.Kinds);
            }

            writer.Write(pieces.Count);

            for (int i = 0; i < pieces.Count; i++)
            {
                EquipmentEntry piece = pieces[i];

                writer.Write(Fnv1a64.Hash(piece.Name));
                writer.Write(DatabaseExport.HashOrNone(piece.NameKey));
                writer.Write(DatabaseExport.HashOrNone(piece.DescriptionKey));
                writer.Write(Fnv1a64.Hash(piece.Kind));
                DatabaseExport.WritePrices(writer, piece);
                WriteHashes(writer, piece.WornBy);
            }

            writer.Flush();

            return stream.ToArray();
        }

        /// <summary>The file a player reads: the description, then each kind's icon.</summary>
        internal static byte[] Write(EquipmentDatabaseAsset database, IIconEncoder icons, ISheetTexts texts)
        {
            byte[] description = Describe(database, icons, texts);

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteHeader(writer, EquipmentFile.VERSION, description);
            DatabaseExport.WriteKindIcons(writer, database.Kinds, icons);

            writer.Flush();

            return stream.ToArray();
        }

        /// <summary>Whether a file was written from the database and its icons as they are now, by this version.</summary>
        internal static bool IsCurrent(byte[] file, EquipmentDatabaseAsset database, IIconEncoder icons, ISheetTexts texts)
        {
            return DatabaseExport.IsCurrent(file, EquipmentFile.VERSION, Describe(database, icons, texts));
        }

        /// <summary>Whether the project's file holds the database as it is now.</summary>
        internal static bool IsExported(EquipmentDatabaseAsset database)
        {
            if (!File.Exists(FILE_PATH))
            {
                return false;
            }

            byte[] file = File.ReadAllBytes(FILE_PATH);

            return IsCurrent(file, database, new IconEncoder(), new MenuTextValidator());
        }

        /// <summary>Writes the project's file, only when what it holds would change; true when it was written.</summary>
        internal static bool Export(EquipmentDatabaseAsset database)
        {
            byte[] file = Write(database, new IconEncoder(), new MenuTextValidator());

            return DatabaseExport.WriteIfChanged(FILE_PATH, file);
        }

        private static void AddSlotKindProblems(List<string> problems, EquipSlotEntry slot, IReadOnlyList<KindEntry> kinds)
        {
            IReadOnlyList<string> taken = slot.Kinds;

            if (taken.Count == 0)
            {
                problems.Add($"{slot.Name} takes no kind");
                return;
            }

            for (int i = 0; i < taken.Count; i++)
            {
                if (string.IsNullOrEmpty(taken[i]))
                {
                    problems.Add($"{slot.Name}'s kind {i} names nothing");
                }
                else if (DatabaseExport.IndexOfKind(kinds, taken[i]) < 0)
                {
                    problems.Add($"{slot.Name} takes '{taken[i]}', which the database does not declare");
                }
            }
        }

        private static void AddWearerProblems(List<string> problems, EquipmentEntry piece, IReadOnlyList<string> characters)
        {
            IReadOnlyList<string> wornBy = piece.WornBy;

            for (int i = 0; i < wornBy.Count; i++)
            {
                if (string.IsNullOrEmpty(wornBy[i]))
                {
                    problems.Add($"{piece.Name}'s wearer {i} names no one");
                }
                else if (!Holds(characters, wornBy[i]))
                {
                    problems.Add($"{piece.Name} is worn by '{wornBy[i]}', whom no character database holds");
                }
            }
        }

        private static List<string> SheetsOf(IReadOnlyList<EquipSlotEntry> slots, IReadOnlyList<EquipmentEntry> pieces, ISheetTexts texts)
        {
            List<string> sheets = new List<string>();

            for (int i = 0; i < slots.Count; i++)
            {
                DatabaseExport.AddSheet(sheets, slots[i].NameKey);
            }

            for (int i = 0; i < pieces.Count; i++)
            {
                DatabaseExport.AddSheet(sheets, pieces[i].NameKey);
                DatabaseExport.AddMarkupSheets(sheets, pieces[i].DescriptionKey, texts);
            }

            return sheets;
        }

        private static void WriteHashes(BinaryWriter writer, IReadOnlyList<string> names)
        {
            writer.Write((ushort)names.Count);

            for (int i = 0; i < names.Count; i++)
            {
                writer.Write(Fnv1a64.Hash(names[i]));
            }
        }

        private static bool Holds(IReadOnlyList<string> names, string name)
        {
            for (int i = 0; i < names.Count; i++)
            {
                if (names[i] == name)
                {
                    return true;
                }
            }

            return false;
        }

        private static int IndexOfSlot(IReadOnlyList<EquipSlotEntry> slots, string name)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }

        private static int IndexOfPiece(IReadOnlyList<EquipmentEntry> pieces, string name)
        {
            for (int i = 0; i < pieces.Count; i++)
            {
                if (pieces[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
