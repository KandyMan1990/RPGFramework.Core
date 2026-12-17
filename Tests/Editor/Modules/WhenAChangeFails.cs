using System;
using System.Threading.Tasks;
using NUnit.Framework;

namespace RPGFramework.Core.Tests.Modules
{
    internal sealed class WhenAChangeFails
    {
        private ModuleChangeQueue m_Changes;
        private Task              m_Failed;

        [SetUp]
        public void SetUp()
        {
            m_Changes = new ModuleChangeQueue();
            m_Failed  = m_Changes.RunAsync(() => Task.FromException(new InvalidOperationException("No scene")));
        }

        [Test]
        public void ThenWhoeverAskedIsTold()
        {
            Assert.Throws<InvalidOperationException>(() => m_Failed.GetAwaiter().GetResult());
        }

        [Test]
        public void ThenTheNextOneStillRuns()
        {
            bool ran = false;

            m_Changes.RunAsync(() =>
                               {
                                   ran = true;

                                   return Task.CompletedTask;
                               }).GetAwaiter().GetResult();

            Assert.IsTrue(ran);
        }
    }
}
