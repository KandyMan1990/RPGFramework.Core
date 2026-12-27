using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>A game whose lines stay three seconds, or as long as a test says.</summary>
    internal sealed class FakeNoticeStore : INoticeStore
    {
        internal float Seconds;

        internal FakeNoticeStore()
        {
            Seconds = 3f;
        }

        float INoticeStore.Seconds => Seconds;
    }
}
