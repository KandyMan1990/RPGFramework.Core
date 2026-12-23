#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// Authoring only. The dialogue commands a game's <see cref="IDialogueCommandDatabase" /> holds, which the editor cannot
    /// see before the game runs, against those its classes declare: checked as the game starts in play mode, so one
    /// declared but never added is found before a line shows nothing for it.
    /// </summary>
    internal static class DialogueCommandDatabaseCheck
    {
        internal static void Log(IDialogueCommandDatabase database)
        {
            List<string> problems = new List<string>();

            Check(database, FindDeclared(), problems);

            if (problems.Count > 0)
            {
                Debug.LogError($"The game's dialogue commands have {problems.Count} problem(s):\n  {string.Join("\n  ", problems)}");
            }
        }

        internal static void Check(IDialogueCommandDatabase database, DialogueCommandAttribute[] declared, List<string> problems)
        {
            for (int i = 0; i < declared.Length; i++)
            {
                if (!database.Commands.ContainsKey(declared[i].Name))
                {
                    problems.Add($"{{{declared[i].Name}}} is declared but not added, so a line shows nothing for it: add it to the game's {nameof(IDialogueCommandDatabase)}");
                }
            }

            foreach (KeyValuePair<string, IDialogueCommand> added in database.Commands)
            {
                if (DialogueMarkup.IsCommand(added.Key))
                {
                    problems.Add($"{{{added.Key}}} is added, but is a command of the framework's, which is what a line reads it as: rename the game's");
                }
                else if (!Array.Exists(declared, command => command.Name == added.Key))
                {
                    problems.Add($"{{{added.Key}}} is added but no class declares it with [DialogueCommand], so the editor takes a line using it for a mistake");
                }
            }
        }

        /// <summary>The commands the project's classes declare.</summary>
        internal static DialogueCommandAttribute[] FindDeclared()
        {
            TypeCache.TypeCollection   types    = TypeCache.GetTypesWithAttribute<DialogueCommandAttribute>();
            DialogueCommandAttribute[] declared = new DialogueCommandAttribute[types.Count];

            for (int i = 0; i < declared.Length; i++)
            {
                declared[i] = types[i].GetCustomAttribute<DialogueCommandAttribute>(false);
            }

            return declared;
        }
    }
}
#endif
