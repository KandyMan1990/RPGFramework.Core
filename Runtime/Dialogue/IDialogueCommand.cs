namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// A command of the game's own in dialogue, <c>{Weather}</c>: the game's code for the words it stands for, held under
    /// its name in the game's <see cref="IDialogueCommandDatabase" /> and declared to the editor with
    /// <see cref="DialogueCommandAttribute" />.
    /// </summary>
    public interface IDialogueCommand
    {
        /// <summary>
        /// The words shown in the command's place, as plain text: markup in them is not read. Asked for once as each page
        /// holding it opens.
        /// </summary>
        /// <param name="argument">What the writer put after the name, <c>tomorrow</c> in <c>{Weather tomorrow}</c>, or empty.</param>
        string GetText(string argument);
    }
}
