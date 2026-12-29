using System;
using System.Collections.Generic;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Editor.Dialogue;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Tests.Dialogue;
using RPGFramework.Localisation.Editor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>
    /// A project's text in English and French, as a test writes it, in a project whose map holds Money and whose one action
    /// is Confirm.
    /// </summary>
    internal sealed class WrittenTexts : ILocalisationFiles
    {
        internal const string ENGLISH = "en-GB";
        internal const string FRENCH  = "fr-FR";

        private readonly Dictionary<string, string> m_Texts;
        private readonly HashSet<string>            m_Keys;
        private readonly DialogueMarkupValidator    m_Markup;

        internal WrittenTexts()
        {
            IVariableMap         map   = new TestVariableMap().Add(CoreVariables.MONEY, MemoryBank.Persistent, VariableWidth.UInt, 0, 0);
            ProjectDialogueWords words = new ProjectDialogueWords(Array.Empty<CharacterEntry>(), 3, Array.Empty<DialogueCommandAttribute>(), map, null);

            m_Texts  = new Dictionary<string, string>();
            m_Keys   = new HashSet<string>();
            m_Markup = new DialogueMarkupValidator(words, null, new FakeButtonNames("Cross"), null);
        }

        /// <summary>The checks made of it.</summary>
        internal ISheetTexts Texts => new MenuTextValidator(this, m_Markup);

        /// <summary>The same project's check of a message.</summary>
        internal IDialogueMarkupValidator Messages => m_Markup;

        /// <summary>Writes a key's text in English, and in French as the same unless given.</summary>
        internal WrittenTexts Add(string key, string english, string french = null)
        {
            m_Keys.Add(key);
            m_Texts[ENGLISH + key] = english;
            m_Texts[FRENCH  + key] = french ?? english;

            return this;
        }

        Type ILocalisationFiles.MasterType => throw new NotSupportedException();

        string[] ILocalisationFiles.Languages => new[] { ENGLISH, FRENCH };

        string[] ILocalisationFiles.GenerateProblems(ScriptableObject master) => throw new NotSupportedException();

        bool ILocalisationFiles.IsGenerated(ScriptableObject master) => throw new NotSupportedException();

        bool ILocalisationFiles.Generate(ScriptableObject master) => throw new NotSupportedException();

        string[] ILocalisationFiles.GenerateForBuild(ScriptableObject master) => throw new NotSupportedException();

        bool ILocalisationFiles.HasKey(string key) => m_Keys.Contains(key);

        bool ILocalisationFiles.HasSheet(string sheet) => throw new NotSupportedException();

        bool ILocalisationFiles.TryGetText(string key, string language, out string text) => m_Texts.TryGetValue(language + key, out text);
    }
}
