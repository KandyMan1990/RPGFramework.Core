using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A Game Data section showing the project's character database, where the project has two.</summary>
    internal sealed class WhenTheProjectHasSeveralAssetsOfAType
    {
        private const string FIRST  = "Assets/Data/Character Database.asset";
        private const string SECOND = "Assets/Old/Character Database.asset";

        private CharacterDatabase     m_First;
        private CharacterDatabase     m_Second;
        private ProjectAssetInspector m_Inspector;

        [SetUp]
        public void SetUp()
        {
            m_First  = ScriptableObject.CreateInstance<CharacterDatabase>();
            m_Second = ScriptableObject.CreateInstance<CharacterDatabase>();

            IProjectAssets assets = new FakeProjectAssets(new[] { FIRST, SECOND }, new Object[] { m_First, m_Second });

            m_Inspector = new ProjectAssetInspector(typeof(CharacterDatabase), "Character Database", assets);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_First);
            Object.DestroyImmediate(m_Second);
        }

        [Test]
        public void ThenEachCanBePicked()
        {
            DropdownField picker = m_Inspector.Q<DropdownField>();

            Assert.IsNotNull(picker);
            CollectionAssert.AreEqual(new[] { FIRST, SECOND }, picker.choices);
        }

        [Test]
        public void ThenTheFirstIsChosen()
        {
            Assert.AreEqual(FIRST, m_Inspector.Q<DropdownField>().value);
        }
    }
}
