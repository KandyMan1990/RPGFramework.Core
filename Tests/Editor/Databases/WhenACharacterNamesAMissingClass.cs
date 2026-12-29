using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Three characters in a game whose one class is Warrior: one in it, one in none, and one in a class it lacks.</summary>
    internal sealed class WhenACharacterNamesAMissingClass
    {
        private CharacterDatabaseAsset m_Asset;

        [SetUp]
        public void SetUp()
        {
            m_Asset = CharacterAuthoring.Empty();

            CharacterAuthoring.Add(m_Asset, "Fighter",   string.Empty, "Warrior",    null);
            CharacterAuthoring.Add(m_Asset, "Traveller", string.Empty, string.Empty, null);
            CharacterAuthoring.Add(m_Asset, "Stranger",  string.Empty, "Thief",      null);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenExportIsRefused()
        {
            string[] problems = CharacterExport.Problems(m_Asset, new[] { "Warrior" }, new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Stranger is in the class Thief, which the Class Database lacks" }));
        }
    }
}
