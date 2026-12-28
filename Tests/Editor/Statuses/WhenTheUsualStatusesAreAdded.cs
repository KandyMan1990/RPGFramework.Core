using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>Add the Usual Statuses pressed on a database that already has a Zombie of its own, which stops casting.</summary>
    internal sealed class WhenTheUsualStatusesAreAdded
    {
        private StatusDatabaseAsset m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Database = StatusAuthoring.Empty();

            StatusAuthoring.Add(m_Database, UsualStatuses.ZOMBIE);
            StatusAuthoring.SetBox(m_Database, 0, StatusEntry.STOPS_CASTING, true);

            UsualStatuses.AddTo(new SerializedObject(m_Database));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Database);
        }

        [Test]
        public void ThenTheOnesItLacksComeAfterItsOwn()
        {
            string[] names = { UsualStatuses.ZOMBIE, UsualStatuses.POISON, UsualStatuses.BLIND, UsualStatuses.SILENCE, UsualStatuses.PETRIFY, UsualStatuses.BERSERK };

            Assert.That(Names(), Is.EqualTo(names));
        }

        [Test]
        public void ThenTheOneItHasStaysAsItIs()
        {
            StatusEntry zombie = Find(UsualStatuses.ZOMBIE);

            Assert.That(zombie.StopsCasting, Is.True);
            Assert.That(zombie.RefusesHealing, Is.False);
        }

        [Test]
        public void ThenSilenceAndPetrifyStopCasting()
        {
            Assert.That(Find(UsualStatuses.SILENCE).StopsCasting, Is.True);
            Assert.That(Find(UsualStatuses.PETRIFY).StopsCasting, Is.True);
        }

        [Test]
        public void ThenPoisonStopsNothingAndCostsNothing()
        {
            StatusEntry poison = Find(UsualStatuses.POISON);

            Assert.That(poison.StopsCasting || poison.RefusesHealing || poison.EndsWithTheBattle, Is.False);
            Assert.That(poison.Walking.Every, Is.Zero);
        }

        [Test]
        public void ThenOnlyBerserkEndsWithTheBattle()
        {
            IReadOnlyList<StatusEntry> statuses = m_Database.Statuses;

            for (int i = 0; i < statuses.Count; i++)
            {
                Assert.That(statuses[i].EndsWithTheBattle, Is.EqualTo(statuses[i].Name == UsualStatuses.BERSERK), statuses[i].Name);
            }
        }

        [Test]
        public void ThenAddingThemAgainAddsNone()
        {
            UsualStatuses.AddTo(new SerializedObject(m_Database));

            Assert.That(m_Database.Statuses.Count, Is.EqualTo(6));
        }

        private string[] Names()
        {
            string[] names = new string[m_Database.Statuses.Count];

            for (int i = 0; i < names.Length; i++)
            {
                names[i] = m_Database.Statuses[i].Name;
            }

            return names;
        }

        private StatusEntry Find(string name)
        {
            string[] names = Names();

            return m_Database.Statuses[System.Array.IndexOf(names, name)];
        }
    }
}
