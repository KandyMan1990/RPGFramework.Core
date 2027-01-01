namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// What a message's commands stand for where the text alone cannot say: a character's name, a word kept under a key,
    /// a variable's number, what a game's own command gives. Each is only put in once the markup is read.
    /// </summary>
    internal interface IDialogueWords
    {
        /// <summary>The language the words are in, <c>en-GB</c>, by which numbers are written and plural forms chosen.</summary>
        string Language { get; }

        /// <param name="character">The name scripts know the character by, <c>Knight</c>.</param>
        /// <param name="name">The name the player reads; null where this returns false.</param>
        /// <returns>False where the game has no such character.</returns>
        bool TryGetCharacter(string character, out string name);

        /// <param name="slot">A place in the party counted from whoever leads it, 0 the leader.</param>
        /// <param name="name">The name of whoever is there, empty for no one; null where this returns false.</param>
        /// <returns>False where the party has no such place.</returns>
        bool TryGetMember(int slot, out string name);

        /// <param name="key">A key, <c>Items/Potion</c>.</param>
        /// <param name="text">Its text; null where this returns false.</param>
        /// <returns>False where no sheet has it.</returns>
        bool TryGetText(string key, out string text);

        /// <param name="variable">A variable by the name the map lists it by, <c>Money</c> or <c>Roster[0].Level</c>.</param>
        /// <param name="number">What it holds, a Bool 1 or 0; 0 where this returns false.</param>
        /// <returns>False where the map has none of that name, or it holds no whole number a text can show.</returns>
        bool TryGetNumber(string variable, out long number);

        /// <param name="command">A command of the game's own, <c>Weather</c>.</param>
        /// <param name="argument">What the writer put after it, or empty.</param>
        /// <param name="text">What the game gives for it; null where this returns false.</param>
        /// <returns>False where the game has no such command.</returns>
        bool TryGetCommand(string command, string argument, out string text);
    }
}
