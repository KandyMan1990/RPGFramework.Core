namespace RPGFramework.Core.SaveData
{
    /// <summary>
    /// The playthrough put aside while something plays on another save, such as a tutorial that shows a menu holding what it
    /// talks about, and then put back as it was.
    /// </summary>
    public interface IPlaythroughAsideService
    {
        /// <summary>
        /// Puts the playthrough aside, its Persistent and Session variables, and begins <paramref name="save" />, a save
        /// file's bytes, in its place, arriving as a new game does. The play time and the countdown are held; the player's
        /// settings, and the file the playthrough was last saved to, stay as they are, and nothing is written.
        /// </summary>
        void PutAside(byte[] save);

        /// <summary>
        /// Puts the playthrough back as it was put aside, whatever was changed since gone, and lets its clocks go on.
        /// </summary>
        void PutBack();
    }
}
