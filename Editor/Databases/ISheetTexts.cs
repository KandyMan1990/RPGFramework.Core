using RPGFramework.Core.Editor.Dialogue;

namespace RPGFramework.Core.Editor
{
    /// <summary>The project's text, by keys written <c>Sheet/Key</c>, as a database's keys and what they show are checked.</summary>
    internal interface ISheetTexts : IMenuTextValidator
    {
        /// <summary>What is wrong with a description of something with an effect, which can show the numbers the effect is given.</summary>
        /// <param name="key">The description's key.</param>
        /// <param name="hasFirst">Whether the first thing the effect is given is a number, for <c>{Amount}</c>.</param>
        /// <param name="hasSecond">Whether the second is, for <c>{Amount 2}</c>.</param>
        string[] DescriptionProblems(string key, bool hasFirst, bool hasSecond);

        /// <summary>What is wrong with what using something with an effect says.</summary>
        /// <param name="key">The text's key.</param>
        /// <param name="hasName">Whether it is used on one member, for <c>{Name}</c>.</param>
        /// <param name="hasFirst">Whether the first thing the effect is given is a number, for <c>{Amount}</c>.</param>
        /// <param name="hasSecond">Whether the second is, for <c>{Amount 2}</c>.</param>
        string[] NoticeProblems(string key, bool hasName, bool hasFirst, bool hasSecond);
    }
}
