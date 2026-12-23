using System;
using System.Diagnostics;

namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// Tells the editor of a dialogue command of the game's own, on the <see cref="IDialogueCommand" /> that gives its
    /// words, so a line naming it is not a mistake and the Dialogue Preview has something to show. Left out of players.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class DialogueCommandAttribute : Attribute
    {
        /// <summary>What a writer types, as the game's <see cref="IDialogueCommandDatabase" /> holds it.</summary>
        internal string Name { get; }

        /// <summary>Words such as it gives, for the Dialogue Preview.</summary>
        internal string Sample { get; }

        /// <param name="name">What a writer types, <c>Weather</c> for <c>{Weather}</c>. Case matters.</param>
        /// <param name="sample">Words such as it gives, <c>raining</c>, which the Dialogue Preview shows.</param>
        public DialogueCommandAttribute(string name, string sample)
        {
            Name   = name;
            Sample = sample;
        }
    }
}
