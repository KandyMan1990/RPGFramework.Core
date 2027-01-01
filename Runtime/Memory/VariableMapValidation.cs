#if UNITY_EDITOR
using System;
using System.Collections.Generic;

namespace RPGFramework.Core.Memory
{
    /// <summary>
    /// Authoring only. The rules a variable map keeps — names, ids, ranges, records, element defaults and the variables
    /// the framework requires — checked over its variables, so the map's inspector, a field export and a player build
    /// refuse one that breaks them.
    /// </summary>
    internal static class VariableMapValidation
    {
        /// <summary>
        /// A human-readable problem for every duplicate name, overlapping range, negative offset, missing name, count
        /// below one or element default outside its array, for a name scripts cannot use, for a record field that is
        /// misnamed, repeated or empty, for an id that is missing, shared or above <paramref name="lastVariableId" />, for
        /// a required variable the map lacks or declares differently, for a start module default none of
        /// <paramref name="startModules" /> answers to, for a message speed range whose slowest is not above zero or is
        /// faster than its fastest, for a new game's inventory holding an item in two slots, and for the parties waiting not
        /// being the party's size. An empty list means the map is well formed.
        /// </summary>
        internal static string[] Validate(IReadOnlyList<VariableDefinition> variables, uint lastVariableId, RequiredVariable[] requiredVariables, IStartModule[] startModules)
        {
            List<string>    problems = new List<string>();
            HashSet<string> seen     = new HashSet<string>();

            ValidateIds(variables, lastVariableId, problems);

            for (int i = 0; i < variables.Count; i++)
            {
                VariableDefinition variable = variables[i];

                if (string.IsNullOrWhiteSpace(variable.Name))
                {
                    problems.Add($"[{i}] has no name");
                    continue;
                }

                if (!seen.Add(variable.Name))
                {
                    problems.Add($"'{variable.Name}' is declared more than once");
                }

                if (!IsScriptName(variable.Name))
                {
                    problems.Add($"'{variable.Name}' is not a name scripts can use: letters, digits and underscores, not starting with a digit");
                }

                if (variable.Offset < 0)
                {
                    problems.Add($"'{variable.Name}' has a negative offset ({variable.Offset})");
                }

                if (variable.Count < 1)
                {
                    problems.Add($"'{variable.Name}' has a count of {variable.Count}, and a variable holds at least one value");
                }

                ValidateRecordFields(variable, problems);
                ValidateElementDefaults(variable, problems);
            }

            ValidateOverlaps(variables, problems);
            ValidateRequiredVariables(variables, requiredVariables, startModules, problems);

            string[] found = problems.ToArray();

            return found;
        }

        /// <summary>
        /// The places of <paramref name="variables" /> in the list, ordered by bank, then offset, then place: the order a
        /// sweep finds overlaps in, as a variable can overlap only those starting before its end.
        /// </summary>
        internal static int[] ByPlace(IReadOnlyList<VariableDefinition> variables)
        {
            int[] order = new int[variables.Count];

            for (int i = 0; i < order.Length; i++)
            {
                order[i] = i;
            }

            Array.Sort(order, (a, b) =>
                              {
                                  int compared = variables[a].Bank.CompareTo(variables[b].Bank);

                                  if (compared == 0)
                                  {
                                      compared = variables[a].Offset.CompareTo(variables[b].Offset);
                                  }

                                  return compared == 0 ? a.CompareTo(b) : compared;
                              });

            return order;
        }

        // Each pair named once, the earlier in the list first, as one unnamed is reported for its name alone.
        private static void ValidateOverlaps(IReadOnlyList<VariableDefinition> variables, List<string> problems)
        {
            int[] order = ByPlace(variables);

            for (int i = 0; i < order.Length; i++)
            {
                VariableDefinition variable = variables[order[i]];

                for (int j = i + 1; j < order.Length; j++)
                {
                    VariableDefinition other = variables[order[j]];

                    if (other.Bank != variable.Bank || other.Offset >= variable.EndOffset)
                    {
                        break;
                    }

                    int first  = Math.Min(order[i], order[j]);
                    int second = Math.Max(order[i], order[j]);

                    if (variable.Overlaps(other) && !string.IsNullOrWhiteSpace(variables[first].Name))
                    {
                        problems.Add(Overlap(variables[first], variables[second]));
                    }
                }
            }
        }

        private static string Overlap(VariableDefinition variable, VariableDefinition other)
            => $"'{variable.Name}' ({variable.Bank} {variable.Offset}..{variable.EndOffset}) overlaps '{other.Name}' ({other.Offset}..{other.EndOffset})";

        private static void ValidateIds(IReadOnlyList<VariableDefinition> variables, uint lastVariableId, List<string> problems)
        {
            HashSet<uint> ids = new HashSet<uint>();

            for (int i = 0; i < variables.Count; i++)
            {
                VariableDefinition variable = variables[i];

                if (variable.Id == 0 || variable.Id > lastVariableId || !ids.Add(variable.Id))
                {
                    problems.Add($"'{variable.Name}' has no id of its own. Open the map's inspector, which assigns one");
                }

                HashSet<ushort> fieldIds = new HashSet<ushort>();

                for (int j = 0; j < variable.Fields.Count; j++)
                {
                    VariableRecordField field = variable.Fields[j];

                    if (field.Id == 0 || !fieldIds.Add(field.Id))
                    {
                        problems.Add($"'{variable.Name}.{field.Name}' has no id of its own. Open the map's inspector, which assigns one");
                    }
                }
            }
        }

        private static void ValidateRecordFields(VariableDefinition variable, List<string> problems)
        {
            HashSet<string> names = new HashSet<string>();

            for (int i = 0; i < variable.Fields.Count; i++)
            {
                VariableRecordField field = variable.Fields[i];

                if (!IsScriptName(field.Name))
                {
                    problems.Add($"'{variable.Name}' has a field called '{field.Name}', which scripts cannot use: letters, digits and underscores, not starting with a digit");
                }

                if (!names.Add(field.Name))
                {
                    problems.Add($"'{variable.Name}' has more than one field called '{field.Name}'");
                }

                if (field.Count < 1)
                {
                    string path = VariablePath.Field(variable.Name, field.Name);

                    problems.Add($"'{path}' has a count of {field.Count}, and a field holds at least one value");
                }
            }
        }

        private static void ValidateElementDefaults(VariableDefinition variable, List<string> problems)
        {
            HashSet<string> described = new HashSet<string>();

            for (int i = 0; i < variable.ElementDefaults.Count; i++)
            {
                VariableElementDefault elementDefault = variable.ElementDefaults[i];

                string where = VariablePath.Element(variable.Name, elementDefault.Index);

                if (variable.IsRecord)
                {
                    string field = VariablePath.Field(where, elementDefault.Field);

                    where = VariablePath.Element(field, elementDefault.FieldIndex);
                }

                if (elementDefault.Index < 0 || elementDefault.Index >= variable.Count)
                {
                    problems.Add($"'{variable.Name}' has a default for {where}, outside its {variable.Count} element(s)");
                }

                if (!variable.IsRecord && elementDefault.Field.Length > 0)
                {
                    problems.Add($"'{variable.Name}' is not a record, and has a default for a field called '{elementDefault.Field}'");
                }

                if (variable.IsRecord)
                {
                    if (!variable.TryGetField(elementDefault.Field, out VariableRecordField field, out int _))
                    {
                        problems.Add($"'{variable.Name}' has a default for {where}, and has no field called '{elementDefault.Field}'");
                    }
                    else if (elementDefault.FieldIndex < 0 || elementDefault.FieldIndex >= field.Count)
                    {
                        problems.Add($"'{variable.Name}' has a default for {where}, outside the field's {field.Count} element(s)");
                    }
                }

                if (!described.Add(where))
                {
                    problems.Add($"'{variable.Name}' has more than one default for {where}");
                }
            }
        }

        private static void ValidateRequiredRecord(VariableDefinition variable, RequiredVariable required, List<string> problems)
        {
            if (variable.Bank != required.Bank || !variable.IsRecord || (!required.CountIsTheGames && variable.Count != required.Count))
            {
                string wanted = required.CountIsTheGames ? "records" : $"{required.Count} record(s)";

                problems.Add($"'{required.Name}' is declared as {variable.Bank} {(variable.IsRecord ? $"{variable.Count} record(s)" : "values")}, but the framework reads it as {required.Bank} {wanted}");
                return;
            }

            for (int i = 0; i < required.Fields.Length; i++)
            {
                VariableRecordField wanted = required.Fields[i];
                VariableRecordField field  = null;

                for (int j = 0; j < variable.Fields.Count && field == null; j++)
                {
                    if (variable.Fields[j].Name == wanted.Name)
                    {
                        field = variable.Fields[j];
                    }
                }

                if (field == null)
                {
                    problems.Add($"'{required.Name}' has no field '{wanted.Name}', which the framework reads");
                }
                else if (Array.IndexOf(required.FieldsWithTheGamesCount, wanted.Name) >= 0)
                {
                    if (field.Width != wanted.Width)
                    {
                        problems.Add($"'{required.Name}.{wanted.Name}' is declared as {field.Width}, but the framework reads it as {wanted.Width}");
                    }
                }
                else if (field.Width != wanted.Width || field.Count != wanted.Count)
                {
                    problems.Add($"'{required.Name}.{wanted.Name}' is declared as {field.Count} {field.Width}, but the framework reads it as {wanted.Count} {wanted.Width}");
                }
            }
        }

        private static void ValidateRequiredVariables(IReadOnlyList<VariableDefinition> variables, RequiredVariable[] requiredVariables, IStartModule[] startModules, List<string> problems)
        {
            for (int i = 0; i < requiredVariables.Length; i++)
            {
                RequiredVariable required = requiredVariables[i];

                if (!TryFind(variables, required.Name, out VariableDefinition variable))
                {
                    problems.Add($"'{required.Name}' is required by the framework and is not declared — use Add Missing Required Variables. {required.Description}");
                    continue;
                }

                if (required.Fields != null)
                {
                    ValidateRequiredRecord(variable, required, problems);
                    continue;
                }

                if (variable.Bank != required.Bank || variable.Width != required.Width)
                {
                    problems.Add($"'{required.Name}' is declared as {variable.Bank} {variable.Width}, but the framework reads it as {required.Bank} {required.Width}");
                }

                if (!required.CountIsTheGames && variable.Count != 1)
                {
                    problems.Add($"'{required.Name}' is declared as an array of {variable.Count}, but the framework reads it as a single value");
                }

                if (variable.IsRecord)
                {
                    problems.Add($"'{required.Name}' is declared as a record, but the framework reads it as {(required.CountIsTheGames ? $"an array of {required.Width}" : $"a single {required.Width}")}");
                }
            }

            ValidateStartModule(variables, startModules, problems);
            ValidateMessageSpeedRange(variables, problems);
            ValidateMessageWindowSeconds(variables, problems);
            ValidatePauseBlinkSeconds(variables, problems);
            ValidateNoticeSeconds(variables, problems);
            ValidateInventory(variables, CoreVariables.INVENTORY,           problems);
            ValidateInventory(variables, CoreVariables.EQUIPMENT_INVENTORY, problems);
            ValidateParties(variables, problems);
        }

        private static void ValidateParties(IReadOnlyList<VariableDefinition> variables, List<string> problems)
        {
            if (!TryFind(variables, CoreVariables.PARTY, out VariableDefinition party) ||
                !TryFind(variables, CoreVariables.PARTIES, out VariableDefinition parties) ||
                !parties.TryGetField(CoreVariables.PARTY_MEMBERS, out VariableRecordField members, out int _) ||
                members.Count == party.Count)
            {
                return;
            }

            problems.Add($"'{CoreVariables.PARTIES}.{CoreVariables.PARTY_MEMBERS}' holds {members.Count} members but '{CoreVariables.PARTY}' has {party.Count} slots, and a party waiting is the size of the one being played. Give it as many");
        }

        private static void ValidateStartModule(IReadOnlyList<VariableDefinition> variables, IStartModule[] startModules, List<string> problems)
        {
            if (!TryFind(variables, CoreVariables.CURRENT_MODULE, out VariableDefinition currentModule))
            {
                return;
            }

            byte startModule = (byte)currentModule.DefaultValue;

            for (int i = 0; i < startModules.Length; i++)
            {
                IStartModule module = startModules[i];

                if (module.ModuleId == startModule)
                {
                    return;
                }
            }

            problems.Add($"'{CoreVariables.CURRENT_MODULE}' defaults to module [{startModule}], which is not a module a game can begin in. Choose one in the Variable Map inspector");
        }

        // Equal ends are allowed, for a game that offers the player no choice.
        private static void ValidateMessageSpeedRange(IReadOnlyList<VariableDefinition> variables, List<string> problems)
        {
            if (!TryFind(variables, CoreVariables.MESSAGE_SPEED_SLOWEST, out VariableDefinition slowestVariable) ||
                !TryFind(variables, CoreVariables.MESSAGE_SPEED_FASTEST, out VariableDefinition fastestVariable) ||
                slowestVariable.Width != VariableWidth.Float || fastestVariable.Width != VariableWidth.Float)
            {
                return;
            }

            float slowest = VariableDefaults.ToFloat(slowestVariable.DefaultValue);
            float fastest = VariableDefaults.ToFloat(fastestVariable.DefaultValue);

            if (slowest <= 0f)
            {
                problems.Add($"'{CoreVariables.MESSAGE_SPEED_SLOWEST}' defaults to {slowest} characters a second, but text must type at more than none");
            }

            if (slowest > fastest)
            {
                problems.Add($"'{CoreVariables.MESSAGE_SPEED_SLOWEST}' defaults to {slowest} characters a second, faster than the {fastest} of '{CoreVariables.MESSAGE_SPEED_FASTEST}'");
            }
        }

        private static void ValidateMessageWindowSeconds(IReadOnlyList<VariableDefinition> variables, List<string> problems)
        {
            if (!TryFind(variables, CoreVariables.MESSAGE_WINDOW_SECONDS, out VariableDefinition variable) || variable.Width != VariableWidth.Float)
            {
                return;
            }

            float seconds = VariableDefaults.ToFloat(variable.DefaultValue);

            if (seconds < 0f)
            {
                problems.Add($"'{CoreVariables.MESSAGE_WINDOW_SECONDS}' defaults to {seconds} seconds, but a window cannot open in less than none");
            }
        }

        private static void ValidatePauseBlinkSeconds(IReadOnlyList<VariableDefinition> variables, List<string> problems)
        {
            if (!TryFind(variables, CoreVariables.PAUSE_BLINK_SECONDS, out VariableDefinition variable) || variable.Width != VariableWidth.Float)
            {
                return;
            }

            float seconds = VariableDefaults.ToFloat(variable.DefaultValue);

            if (seconds <= 0f)
            {
                problems.Add($"'{CoreVariables.PAUSE_BLINK_SECONDS}' defaults to {seconds} seconds, but a blink must last some time");
            }
        }

        private static void ValidateNoticeSeconds(IReadOnlyList<VariableDefinition> variables, List<string> problems)
        {
            if (!TryFind(variables, CoreVariables.NOTICE_SECONDS, out VariableDefinition variable) || variable.Width != VariableWidth.Float)
            {
                return;
            }

            float seconds = VariableDefaults.ToFloat(variable.DefaultValue);

            if (seconds <= 0f)
            {
                problems.Add($"'{CoreVariables.NOTICE_SECONDS}' defaults to {seconds} seconds, but a line must stay some time to be read");
            }
        }

        // The inventory stores keep an item to one slot, adding onto it, so a new game must start with it in one.
        private static void ValidateInventory(IReadOnlyList<VariableDefinition> variables, string name, List<string> problems)
        {
            if (!TryFind(variables, name, out VariableDefinition inventory) || !TryFindField(inventory, CoreVariables.INVENTORY_ITEM, out VariableRecordField itemField))
            {
                return;
            }

            ulong[] items = new ulong[inventory.Count];

            for (int slot = 0; slot < items.Length; slot++)
            {
                items[slot] = inventory.GetDefault(slot, itemField, 0);

                int first = items[slot] == 0 ? -1 : Array.IndexOf(items, items[slot], 0, slot);

                if (first >= 0)
                {
                    problems.Add($"'{name}' starts a new game with one item in slots {first} and {slot}, where an item has one slot: give it one, with the count of both");
                }
            }
        }

        private static bool TryFindField(VariableDefinition record, string name, out VariableRecordField found)
        {
            IReadOnlyList<VariableRecordField> fields = record.Fields;

            for (int i = 0; i < fields.Count; i++)
            {
                if (fields[i].Name == name)
                {
                    found = fields[i];
                    return true;
                }
            }

            found = null;
            return false;
        }

        /// <summary>
        /// Letters, digits and underscores, not starting with a digit — what a variable or a record field can be called,
        /// since scripts name them in text beside <c>[</c> and <c>.</c>.
        /// </summary>
        internal static bool IsScriptName(string name)
        {
            bool isScriptName = !string.IsNullOrEmpty(name) && !char.IsDigit(name[0]);

            if (isScriptName)
            {
                for (int i = 0; i < name.Length; i++)
                {
                    char c = name[i];

                    if (!char.IsLetterOrDigit(c) && c != '_')
                    {
                        isScriptName = false;
                        break;
                    }
                }
            }

            return isScriptName;
        }

        // Last wins, as the map's own lookup by name does.
        private static bool TryFind(IReadOnlyList<VariableDefinition> variables, string name, out VariableDefinition found)
        {
            found = null;

            for (int i = 0; i < variables.Count; i++)
            {
                if (variables[i].Name == name)
                {
                    found = variables[i];
                }
            }

            bool any = found != null;

            return any;
        }
    }
}
#endif
