using System;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Editor.Dialogue;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>Sheets holding every key, no text of theirs having a command, for a test whose text is not what it checks.</summary>
    internal sealed class EveryKey : ISheetTexts
    {
        bool IMenuTextValidator.Holds(string key) => true;

        string[] ISheetTexts.DescriptionProblems(string key, bool hasFirst, bool hasSecond) => Array.Empty<string>();

        string[] ISheetTexts.NoticeProblems(string key, bool hasName, bool hasFirst, bool hasSecond) => Array.Empty<string>();

        string[] IMenuTextValidator.Problems(string key) => Array.Empty<string>();

        string[] IMenuTextValidator.MessageProblems(string key) => Array.Empty<string>();

        string[] IMenuTextValidator.PlainProblems(string key) => Array.Empty<string>();

        string[] IMenuTextValidator.KeysShown(string key) => Array.Empty<string>();
    }
}
