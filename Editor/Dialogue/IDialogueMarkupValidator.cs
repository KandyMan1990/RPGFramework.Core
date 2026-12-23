namespace RPGFramework.Core.Editor.Dialogue
{
    /// <summary>A line's dialogue markup checked, as a writer's text arrives and while they can still fix it.</summary>
    public interface IDialogueMarkupValidator
    {
        /// <summary>
        /// What is wrong with the markup of every page of <paramref name="source" />; none when it reads. A key the line
        /// names is not looked for, as it may be arriving with the line: <see cref="KeysShown" /> gives those to check once
        /// the text is in.
        /// </summary>
        /// <param name="language">The language it is written in, <c>en-GB</c>, by which a word's plural forms are counted.</param>
        string[] Validate(string source, string language);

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
