namespace RPGFramework.Core.Editor
{
    /// <summary>How a class says how much experience each level takes.</summary>
    internal enum ExperienceWay
    {
        /// <summary>What the second level takes, and how much more than the one before each level after it does.</summary>
        Formula = 0,

        /// <summary>A curve from the first level to the last, and all the experience the last takes.</summary>
        Drawn = 1,

        /// <summary>A number for each level.</summary>
        Typed = 2
    }
}
