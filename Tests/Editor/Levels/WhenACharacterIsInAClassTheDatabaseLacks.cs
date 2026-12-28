using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>A class database of one class, and three characters: in it, in none, and in one it does not hold.</summary>
    internal sealed class WhenACharacterIsInAClassTheDatabaseLacks
    {
        private ClassDatabaseAsset m_Classes;
        private CharacterDatabase  m_Characters;

        [SetUp]
        public void SetUp()
        {
            m_Classes = ClassAuthoring.Empty();
            ClassAuthoring.AddFormula(m_Classes, "Warrior", 99, 100, 0);

            m_Characters = ScriptableObject.CreateInstance<CharacterDatabase>();
            ClassAuthoring.AddCharacter(m_Characters, "Fighter", "Warrior");
            ClassAuthoring.AddCharacter(m_Characters, "Traveller", string.Empty);
            ClassAuthoring.AddCharacter(m_Characters, "Stranger", "Thief");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Classes);
            Object.DestroyImmediate(m_Characters);
        }

        [Test]
        public void ThenOnlyTheyAreAProblem()
        {
            string[] problems = ClassExport.Problems(m_Classes, m_Characters.Characters);

            Assert.That(problems, Is.EqualTo(new[] { "Stranger is in the class Thief, which the Class Database lacks" }));
        }
    }
}
