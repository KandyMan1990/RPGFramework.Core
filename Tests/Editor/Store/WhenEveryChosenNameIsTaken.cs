using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Both records holding a name, and a third character to be named.</summary>
    internal sealed class WhenEveryChosenNameIsTaken
    {
        private ChosenNames m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new ChosenNames();
            m_Names.Store.SetName(ChosenNames.HERO, "Bob");
            m_Names.Store.SetName(ChosenNames.PET,  "Rex");
        }

        [Test]
        public void ThenNothingIsKept()
        {
            LogAssert.Expect(LogType.Warning, new Regex("no record for character"));

            m_Names.Store.SetName(ChosenNames.RIVAL, "Max");

            Assert.IsNull(m_Names.Read(ChosenNames.RIVAL));
        }

        [Test]
        public void ThenOneOfThemCanStillBeNamedAgain()
        {
            m_Names.Store.SetName(ChosenNames.HERO, "Bill");

            Assert.AreEqual("Bill", m_Names.Read(ChosenNames.HERO));
        }
    }
}
