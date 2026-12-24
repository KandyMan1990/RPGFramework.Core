using System;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>The usual spell database exported, its file then checked against it as the build check does.</summary>
    internal sealed class WhenASpellFileIsCheckedAgainstItsDatabase
    {
        private SpellDatabaseAsset m_Asset;
        private byte[]             m_File;

        [SetUp]
        public void SetUp()
        {
            m_Asset = SpellAuthoring.Usual();
            m_File  = SpellExport.Write(m_Asset, new EveryKey());
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenTheFileAsWrittenIsCurrent()
        {
            bool current = SpellExport.IsCurrent(m_File, m_Asset, new EveryKey());

            Assert.That(current, Is.True);
        }

        [Test]
        public void ThenASpellRenamedSinceMakesItStale()
        {
            SpellAuthoring.SetSpellText(m_Asset, SpellAuthoring.SOOTHE_SPELL, SpellEntry.NAME, "Calm");

            bool current = SpellExport.IsCurrent(m_File, m_Asset, new EveryKey());

            Assert.That(current, Is.False);
        }

        [Test]
        public void ThenAnEffectsSoundChangedSinceMakesItStale()
        {
            SpellAuthoring.SetEffectSound(m_Asset, 0, 0x50FF);

            bool current = SpellExport.IsCurrent(m_File, m_Asset, new EveryKey());

            Assert.That(current, Is.False);
        }

        [Test]
        public void ThenAFileOfAnotherVersionIsStale()
        {
            m_File[0]++;

            bool current = SpellExport.IsCurrent(m_File, m_Asset, new EveryKey());

            Assert.That(current, Is.False);
        }

        [Test]
        public void ThenAFileCutShortIsStale()
        {
            byte[] cut = new byte[10];

            Array.Copy(m_File, cut, cut.Length);

            bool current = SpellExport.IsCurrent(cut, m_Asset, new EveryKey());

            Assert.That(current, Is.False);
        }
    }
}
