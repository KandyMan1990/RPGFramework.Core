using System;
using RPGFramework.Localisation.Editor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>The text last generated: Items/Potion and Knight's name, each in the language asked for.</summary>
    internal sealed class FakeGeneratedText : ILocalisationFiles
    {
        Type ILocalisationFiles.MasterType => throw new NotSupportedException();

        string[] ILocalisationFiles.Languages => throw new NotSupportedException();

        string[] ILocalisationFiles.GenerateProblems(ScriptableObject master) => throw new NotSupportedException();

        bool ILocalisationFiles.IsGenerated(ScriptableObject master) => throw new NotSupportedException();

        bool ILocalisationFiles.Generate(ScriptableObject master) => throw new NotSupportedException();

        string[] ILocalisationFiles.GenerateForBuild(ScriptableObject master) => throw new NotSupportedException();

        bool ILocalisationFiles.HasKey(string key) => throw new NotSupportedException();

        bool ILocalisationFiles.HasSheet(string sheet) => throw new NotSupportedException();

        bool ILocalisationFiles.TryGetText(string key, string language, out string text)
        {
            text = key == "Items/Potion" || key == Characters.KNIGHTS_KEY ? $"{key} in {language}" : null;

            return text != null;
        }
    }
}
