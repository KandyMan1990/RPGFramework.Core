using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>Saving allowed or not, as a fixture sets it.</summary>
    internal sealed class FakeSaveEnabledStore : ISaveEnabledStore
    {
        private bool m_Enabled;

        internal FakeSaveEnabledStore(bool enabled)
        {
            m_Enabled = enabled;
        }

        bool ISaveEnabledStore.IsSaveEnabled => m_Enabled;

        void ISaveEnabledStore.SetSaveEnabled(bool enabled)
        {
            m_Enabled = enabled;
        }

        void ISaveEnabledStore.ResetSaveEnabled()
        {
        }
    }
}
