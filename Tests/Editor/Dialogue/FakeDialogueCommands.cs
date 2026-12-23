using System.Collections.Generic;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>A game's own commands under these names, each saying how it was asked.</summary>
    internal sealed class FakeDialogueCommands : IDialogueCommandDatabase
    {
        private readonly Dictionary<string, IDialogueCommand> m_Commands;

        internal FakeDialogueCommands(params string[] names)
        {
            m_Commands = new Dictionary<string, IDialogueCommand>();

            for (int i = 0; i < names.Length; i++)
            {
                m_Commands.Add(names[i], new Echo());
            }
        }

        IReadOnlyDictionary<string, IDialogueCommand> IDialogueCommandDatabase.Commands => m_Commands;

        private sealed class Echo : IDialogueCommand
        {
            string IDialogueCommand.GetText(string argument) => $"asked {argument}";
        }
    }
}
