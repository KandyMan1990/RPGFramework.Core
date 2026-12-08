using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A Game Data section showing the project's character database, where the project has none.</summary>
    internal sealed class WhenTheProjectHasNoAssetOfAType
    {
        private const string TITLE = "Character Database";

        private ProjectAssetInspector m_Inspector;

        [SetUp]
        public void SetUp()
        {
            IProjectAssets assets = new FakeProjectAssets(Array.Empty<string>(), Array.Empty<Object>());

            m_Inspector = new ProjectAssetInspector(typeof(CharacterDatabase), TITLE, assets);
        }

        [Test]
        public void ThenItOffersToCreateOne()
        {
            Button create = m_Inspector.Q<Button>();

            Assert.IsNotNull(create);
            Assert.AreEqual("Create " + TITLE, create.text);
        }

        [Test]
        public void ThenNoInspectorIsShown()
        {
            Assert.IsNull(m_Inspector.Q<InspectorElement>());
        }
    }
}
