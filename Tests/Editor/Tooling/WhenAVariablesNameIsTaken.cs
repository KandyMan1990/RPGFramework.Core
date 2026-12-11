using System;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Tests.Databases;
using RPGFramework.Core.Tests.Memory;
using UnityEditor;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>The Variable Map's chosen variable renamed to another's name.</summary>
    internal sealed class WhenAVariablesNameIsTaken
    {
        private VariableMapAsset m_Map;
        private VisualElement    m_Detail;

        [SetUp]
        public void SetUp()
        {
            m_Map = TestVariables.Map("a", "b");

            MapAuthoring.Rename(m_Map, "b", "a");

            IEntryList variables = new MapVariables(new SerializedObject(m_Map), Array.Empty<IVariableReaders>());

            m_Detail = variables.Detail(1);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenTheDetailSaysSo()
        {
            List<HelpBox> notes = m_Detail.Query<HelpBox>().ToList();
            bool          said  = false;

            for (int i = 0; i < notes.Count; i++)
            {
                said |= notes[i].text == "'a' is already declared in this map." && notes[i].style.display == DisplayStyle.Flex;
            }

            Assert.IsTrue(said);
        }
    }
}
