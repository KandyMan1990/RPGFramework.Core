using RPGFramework.Core.Memory;
using RPGFramework.Core.PlayerLoop;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// How long the playthrough has been played, in whole seconds.
    /// </summary>
    public interface IPlayTimeStore
    {
        /// <summary>The whole seconds played so far, saved with the game.</summary>
        uint PlayTime { get; }

        /// <summary>
        /// Start the clock afresh, as the player leaves the title for the game. It runs from then on, in every module,
        /// until <see cref="StopCounting" />; starting it while it runs does nothing.
        /// </summary>
        void StartCounting();

        /// <summary>Stop the clock, as the game goes back to the title.</summary>
        void StopCounting();

        /// <summary>
        /// Hold the clock while a module pauses, the fraction of a second it had waiting for
        /// <see cref="ResumeCounting" />, so a pause takes nothing from the play time or the countdown. Does nothing
        /// unless it is counting.
        /// </summary>
        void PauseCounting();

        /// <summary>
        /// Carry on from where <see cref="PauseCounting" /> held the clock; does nothing unless it is held.
        /// </summary>
        void ResumeCounting();
    }

    /// <summary>
    /// Counts <see cref="CoreVariables.PLAY_TIME" /> up once the game has started, in every module, in real time rather
    /// than scaled time, and the countdown down beside it. Whole seconds are what is saved; the fraction is carried
    /// from frame to frame, since adding each frame's time to a float would drift within hours of play, and across a
    /// pause, but not into the next playthrough.
    /// </summary>
    internal sealed class PlayTimeCounter : IPlayTimeStore, IUpdatable
    {
        private readonly IMemoryService  m_MemoryService;
        private readonly IFrameClock     m_FrameClock;
        private readonly ICountdownStore m_Countdown;
        private readonly ushort          m_Address;

        private float m_Fraction;
        private bool  m_Counting;
        private bool  m_Paused;

        public PlayTimeCounter(IMemoryService memoryService, IVariableMap variableMap, IFrameClock frameClock, ICountdownStore countdown)
        {
            variableMap.TryGetVariable(CoreVariables.PLAY_TIME, out VariableDefinition playTime);

            m_MemoryService = memoryService;
            m_FrameClock    = frameClock;
            m_Countdown     = countdown;
            m_Address       = (ushort)playTime.Offset;
            m_Fraction      = 0f;
            m_Counting      = false;
            m_Paused        = false;
        }

        uint IPlayTimeStore.PlayTime
        {
            get
            {
                uint seconds = m_MemoryService.ReadUint(MemoryBank.Persistent, m_Address);

                return seconds;
            }
        }

        void IPlayTimeStore.StartCounting()
        {
            if (m_Counting)
            {
                return;
            }

            m_Counting = true;
            m_Paused   = false;
            m_Fraction = 0f;

            UpdateManager.RegisterUpdatable(this);
        }

        void IPlayTimeStore.StopCounting()
        {
            m_Paused = false;

            if (!m_Counting)
            {
                return;
            }

            m_Counting = false;

            UpdateManager.UnregisterUpdatable(this);
        }

        void IPlayTimeStore.PauseCounting()
        {
            if (!m_Counting)
            {
                return;
            }

            m_Counting = false;
            m_Paused   = true;

            UpdateManager.UnregisterUpdatable(this);
        }

        void IPlayTimeStore.ResumeCounting()
        {
            if (!m_Paused)
            {
                return;
            }

            m_Counting = true;
            m_Paused   = false;

            UpdateManager.RegisterUpdatable(this);
        }

        void IUpdatable.Update()
        {
            Advance(m_FrameClock.UnscaledDeltaTime);
        }

        private void Advance(float deltaTime)
        {
            m_Fraction += deltaTime;

            if (m_Fraction < 1f)
            {
                return;
            }

            uint seconds = (uint)m_Fraction;
            m_Fraction -= seconds;

            uint playTime = m_MemoryService.ReadUint(MemoryBank.Persistent, m_Address);

            m_MemoryService.WriteUint(MemoryBank.Persistent, m_Address, playTime + seconds);

            uint left = m_Countdown.Seconds;

            if (left > 0)
            {
                m_Countdown.SetSeconds(left > seconds ? left - seconds : 0);
            }
        }
    }
}
