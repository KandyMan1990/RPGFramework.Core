using System.Collections.Generic;
using System.Xml.Linq;
using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>
    /// Two bundles' manifests, as Unity writes them: a script, engine classes, and classes only the data names, the second
    /// bundle holding some of the first's again.
    /// </summary>
    internal sealed class WhenABundlesTypesAreRead
    {
        private const string FIRST =
            "ManifestFileVersion: 0\n"
          + "ClassTypes:\n"
          + "- Class: 70\n"
          + "  Script: {instanceID: 0}\n"
          + "- Class: 115\n"
          + "  Script: {instanceID: 0}\n"
          + "- Class: 114\n"
          + "  Script: {fileID: 11500000, guid: b88614281953945d2936b346b905db57, type: 3}\n"
          + "SerializeReferenceClassIdentifiers:\n"
          + "- AssemblyName: Game\n"
          + "  ClassName: Game.Shapes.Square\n"
          + "- AssemblyName: Game\n"
          + "  ClassName: Game.Shapes.Square/Corner\n"
          + "Assets:\n"
          + "- Assets/Field/Town.prefab\n"
          + "Dependencies: []\n";

        private const string SECOND =
            "ManifestFileVersion: 0\r\n"
          + "ClassTypes:\r\n"
          + "- Class: 70\r\n"
          + "  Script: {instanceID: 0}\r\n"
          + "- Class: 114\r\n"
          + "  Script: {fileID: 11500000, guid: b88614281953945d2936b346b905db57, type: 3}\r\n"
          + "SerializeReferenceClassIdentifiers:\r\n"
          + "- AssemblyName: Game\r\n"
          + "  ClassName: Game.Shapes.Square\r\n"
          + "- AssemblyName: Another\r\n"
          + "  ClassName: Another.Circle\r\n";

        private XElement m_Linker;

        [SetUp]
        public void SetUp()
        {
            m_Linker = XElement.Parse(BundledTypes.LinkXml(new[] { FIRST, SECOND }, new FakeUnityTypes()));
        }

        [Test]
        public void ThenItsScriptsAreKept()
        {
            CollectionAssert.Contains(TypesOf(FakeUnityTypes.Script.Assembly.GetName().Name), FakeUnityTypes.Script.FullName.Replace('+', '/'));
        }

        [Test]
        public void ThenTheEnginesClassesAreKept()
        {
            CollectionAssert.AreEqual(new[] { FakeUnityTypes.Engine.FullName }, TypesOf(FakeUnityTypes.Engine.Assembly.GetName().Name));
        }

        [Test]
        public void ThenAClassOnlyItsDataNamesIsKept()
        {
            CollectionAssert.AreEqual(new[] { "Another.Circle" }, TypesOf("Another"));
        }

        [Test]
        public void ThenATypeInTwoBundlesIsNamedOnce()
        {
            CollectionAssert.AreEqual(new[] { "Game.Shapes.Square", "Game.Shapes.Square/Corner" }, TypesOf("Game"));
        }

        [Test]
        public void ThenAllOfEachTypeIsKept()
        {
            foreach (XElement type in m_Linker.Descendants("type"))
            {
                Assert.AreEqual("all", (string)type.Attribute("preserve"), (string)type.Attribute("fullname"));
            }
        }

        [Test]
        public void ThenAnAssemblyThePlayerLacksIsNoError()
        {
            foreach (XElement assembly in m_Linker.Elements("assembly"))
            {
                Assert.AreEqual("1", (string)assembly.Attribute("ignoreIfMissing"), (string)assembly.Attribute("fullname"));
            }
        }

        [Test]
        public void ThenTheOrderOfTheBundlesChangesNothing()
        {
            Assert.AreEqual(BundledTypes.LinkXml(new[] { SECOND, FIRST }, new FakeUnityTypes()), m_Linker.ToString());
        }

        private string[] TypesOf(string assemblyName)
        {
            List<string> types = new List<string>();

            foreach (XElement assembly in m_Linker.Elements("assembly"))
            {
                if ((string)assembly.Attribute("fullname") != assemblyName)
                {
                    continue;
                }

                foreach (XElement type in assembly.Elements("type"))
                {
                    types.Add((string)type.Attribute("fullname"));
                }
            }

            return types.ToArray();
        }
    }
}
