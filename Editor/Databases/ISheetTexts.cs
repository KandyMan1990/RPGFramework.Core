using RPGFramework.Core.Editor.Dialogue;

namespace RPGFramework.Core.Editor
{
    /// <summary>The project's text, by keys written <c>Sheet/Key</c>, as a database's keys and what they show are checked.</summary>
    internal interface ISheetTexts : IMenuTextValidator
    {
        /// <summary>Whether a sheet holds the key.</summary>
        bool Holds(string key);

        /// <summary>What is wrong with a description of something with an effect, which can show the numbers the effect is given.</summary>
        /// <param name="key">The description's key.</param>
        /// <param name="hasFirst">Whether the first thing the effect is given is a number, for <c>{Amount}</c>.</param>
        /// <param name="hasSecond">Whether the second is, for <c>{Amount 2}</c>.</param>
        string[] DescriptionProblems(string key, bool hasFirst, bool hasSecond);
    }
}
