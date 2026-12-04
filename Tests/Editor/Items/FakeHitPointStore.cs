using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>Each roster record's HP and maximum held in two arrays, as the effects write and the tests read them.</summary>
    internal sealed class FakeHitPointStore : IHitPointStore
    {
        private readonly int[] m_HitPoints;
        private readonly int[] m_Maxima;

        internal FakeHitPointStore(int[] hitPoints, int[] maxima)
        {
            m_HitPoints = hitPoints;
            m_Maxima    = maxima;
        }

        internal int HitPoints(int record) => m_HitPoints[record];

        int IHitPointStore.GetHitPoints(int record) => m_HitPoints[record];

        int IHitPointStore.GetMaxHitPoints(int record) => m_Maxima[record];

        void IHitPointStore.SetHitPoints(int record, int hitPoints)
        {
            m_HitPoints[record] = hitPoints;
        }
    }
}
