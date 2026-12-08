using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A tab of three sections from several packages, one of them made to fill a tab it had alone.</summary>
    internal sealed class WhenATabHasSeveralSections
    {
        private VisualElement m_Page;

        [SetUp]
        public void SetUp()
        {
            IGameDataSection[] sections =
            {
                new FakeSection(GameDataTabs.ENCOUNTERS, GameDataTabs.ENCOUNTERS_ORDER, "Encounter Database"),
                new FakeSection(GameDataTabs.ENCOUNTERS, GameDataTabs.ENCOUNTERS_ORDER + 10, "Encounter Config"),
                new FakeFillingSection("Encounter Map")
            };

            m_Page = GameDataPages.Make(new GameDataTab(GameDataTabs.ENCOUNTERS, sections));
        }

        [Test]
        public void ThenItsPageScrolls()
        {
            Assert.IsNotNull(m_Page as ScrollView);
        }

        [Test]
        public void ThenEachIsUnderItsHeading()
        {
            List<Foldout> foldouts = m_Page.Query<Foldout>().ToList();
            string[]      titles   = new string[foldouts.Count];

            for (int i = 0; i < foldouts.Count; i++)
            {
                titles[i] = foldouts[i].text;
            }

            CollectionAssert.AreEqual(new[] { "Encounter Database", "Encounter Config", "Encounter Map" }, titles);
        }
    }
}
