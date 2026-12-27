namespace RPGFramework.Core.Editor.Dialogue
{
    /// <summary>A line's dialogue markup checked, as a writer's text arrives and while they can still fix it.</summary>
    public interface IDialogueMarkupValidator
    {
        /// <summary>
        /// What is wrong with the markup of every page of <paramref name="source" /> wherever it is shown, a menu or a
        /// message; none when it reads. A key the line names is not looked for, as it may be arriving with the line: <see cref="KeysShown" /> gives those to check once
        /// the text is in.
        /// </summary>
        /// <param name="language">The language it is written in, <c>en-GB</c>, by which a word's plural forms are counted.</param>
        string[] Validate(string source, string language);

        /// <summary>
        /// What is wrong with it as a message, what <see cref="Validate" /> finds and what only a menu's text can show: an
        /// item's or a spell's <c>{Amount}</c>.
        /// </summary>
        /// <param name="language">The language it is written in, as for <see cref="Validate" />.</param>
        string[] ValidateMessage(string source, string language);

        /// <summary>
        /// What is wrong with it as a line that waits for no one, Core's <c>NoticeLine</c>, which shows the one number it is
        /// given as <c>{Amount}</c>, and <c>{Name}</c> where it is given what to name.
        /// </summary>
        /// <param name="source">Its text as written.</param>
        /// <param name="language">The language it is written in, as for <see cref="Validate" />.</param>
        /// <param name="hasName">Whether it is given what to name.</param>
        string[] ValidateNotice(string source, string language, bool hasName);

        /// <summary>
        /// Whether <paramref name="source" /> holds what reads as a command, for text another puts in, a name or a word, which
        /// is shown as written, braces and all.
        /// </summary>
        bool HoldsCommand(string source);

        /// <summary>
        /// Every key whose text <paramref name="source" /> shows through its commands: a word's own, a character's name, and
        /// for a place in the party every character's, as anyone may be there. Whatever shows the line needs their sheets
        /// loaded. A command of the game's own is not seen into.
        /// </summary>
        string[] KeysShown(string source);

        /// <summary>
        /// The names of the marks in <paramref name="source" />, <c>Slam</c> for <c>{Mark Slam}</c>, on any of its pages, for
        /// whatever waits for one to see that it is there.
        /// </summary>
        string[] MarksIn(string source);
    }
}
