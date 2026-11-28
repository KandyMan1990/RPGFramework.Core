namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// Whether a press finishes a window's typing early, up to its next wait. A window waiting for no press, a
    /// background one, always types at its speed. The numbers are bytecode and must not change.
    /// </summary>
    public enum MessageSkip : byte
    {
        /// <summary>
        /// As the game's policy, <see cref="Memory.CoreVariables.PRESS_FINISHES_TYPING" />, says.
        /// </summary>
        GamesChoice = 0,

        /// <summary>
        /// A press finishes the typing up to the next wait.
        /// </summary>
        OnPress = 1,

        /// <summary>
        /// No press finishes the typing, for text timed to something else.
        /// </summary>
        Never = 2
    }
}
