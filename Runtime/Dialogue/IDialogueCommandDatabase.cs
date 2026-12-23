using System.Collections.Generic;

namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// The game's own dialogue commands, each by the name a writer types to the code that gives its words. A game
    /// implements it and binds it in its global installer; Core binds one holding none unless the game has.
    /// </summary>
    public interface IDialogueCommandDatabase
    {
        /// <summary>Each command's name, <c>Weather</c>, to what gives its words.</summary>
        IReadOnlyDictionary<string, IDialogueCommand> Commands { get; }
    }

    /// <summary>The commands of a game that has none: Core binds it unless the game's installer binds its own.</summary>
    internal sealed class NullDialogueCommandDatabase : IDialogueCommandDatabase
    {
        private readonly Dictionary<string, IDialogueCommand> m_Commands;

        internal NullDialogueCommandDatabase()
        {
            m_Commands = new Dictionary<string, IDialogueCommand>();
        }

        IReadOnlyDictionary<string, IDialogueCommand> IDialogueCommandDatabase.Commands => m_Commands;
    }
}
