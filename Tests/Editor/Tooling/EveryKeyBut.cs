using System;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Editor.Dialogue;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>Sheets holding every key but one, no text of theirs having a command.</summary>
    internal sealed class EveryKeyBut : ISheetTexts
    {
        private readonly string m_Missing;

        internal EveryKeyBut(string missing)
        {
            m_Missing = missing;
        }

        bool IMenuTextValidator.Holds(string key) => key != m_Missing;

        string[] ISheetTexts.DescriptionProblems(string key, bool hasFirst, bool hasSecond) => Array.Empty<string>();

        string[] ISheetTexts.NoticeProblems(string key, bool hasName, bool hasFirst, bool hasSecond) => Array.Empty<string>();

        string[] IMenuTextValidator.Problems(string key) => Array.Empty<string>();

        string[] IMenuTextValidator.MessageProblems(string key) => Array.Empty<string>();

        string[] IMenuTextValidator.PlainProblems(string key) => Array.Empty<string>();

        string[] IMenuTextValidator.KeysShown(string key) => Array.Empty<string>();
    }
}
