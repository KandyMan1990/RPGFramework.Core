using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>The file a project with no Status Database exports, read back as Core reads it.</summary>
    internal sealed class WhenAProjectHasNoStatuses
    {
        [Test]
        public void ThenItsFileHoldsNone()
        {
            byte[]                file     = StatusExport.WriteEmpty(new FakeIconEncoder(1));
            StatusDatabase        database = new StatusDatabase(new FakeStreamingAssetLoader(file), string.Empty);
            IStatusDatabaseLoader loader   = database;
            IStatusDatabase       statuses = database;

            loader.LoadAsync().GetAwaiter().GetResult();

            Assert.That(statuses.Statuses, Is.Empty);
        }
    }
}
