namespace RPGFramework.Core.Editor.Dialogue
{
    /// <summary>
    /// The texts a menu shows, by their keys, <c>Sheet/Key</c>, checked in every language the project has them in, as last
    /// generated. A language with no text for one yet has nothing wrong.
    /// </summary>
    public interface IMenuTextValidator
    {
        /// <summary>Whether a sheet holds the key, or, in a project with no sheets, the text it was given does in every language.</summary>
        bool Holds(string key);

        /// <summary>What is wrong with a text a menu reads as marked up, each problem beginning with its language.</summary>
        string[] Problems(string key);

        /// <summary>
        /// What is wrong with a text a message window shows, as a tutorial's words are over a menu, each problem beginning with
        /// its language.
        /// </summary>
        string[] MessageProblems(string key);

        /// <summary>What is wrong with a text shown as written, which a command in it would be too, braces and all.</summary>
        string[] PlainProblems(string key);

        /// <summary>
        /// Every key whose text the text shows through its commands, in any language: a word's own, or a character's name.
        /// Whatever shows the text needs their sheets loaded.
        /// </summary>
        string[] KeysShown(string key);
    }
}
