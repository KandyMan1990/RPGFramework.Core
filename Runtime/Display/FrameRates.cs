namespace RPGFramework.Core.Display
{
    /// <summary>The frame rates that are not a number of frames a second.</summary>
    public static class FrameRates
    {
        /// <summary>A frame each time the display shows one, as its quality level says.</summary>
        public const ushort VSYNC = 0;

        /// <summary>As many frames as the machine can draw.</summary>
        public const ushort UNLIMITED = ushort.MaxValue;
    }
}
