namespace RPGFramework.Core.Dialogue
{
    /// <summary>One page of a line, as written: who speaks, from the brackets at its start, and what they say.</summary>
    public sealed class DialoguePage
    {
        internal string SpeakerId { get; }
        internal string Text      { get; }

        /// <summary>Whether a window shows its marker while the page waits to be turned to another.</summary>
        internal bool IsMarked { get; }

        internal DialoguePage(string speakerId, string text, bool isMarked)
        {
            SpeakerId = speakerId;
            Text      = text;
            IsMarked  = isMarked;
        }
    }
}