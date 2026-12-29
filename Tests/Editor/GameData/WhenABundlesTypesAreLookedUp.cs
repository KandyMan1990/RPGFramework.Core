using System;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>
    /// What a manifest names, looked up in Unity itself: the first to fail when a Unity upgrade moves the internal table the
    /// engine's classes are read from.
    /// </summary>
    internal sealed class WhenABundlesTypesAreLookedUp
    {
        private IUnityTypes m_Types;

        [SetUp]
        public void SetUp()
        {
            m_Types = new UnityTypes();
        }

        [Test]
        public void ThenAnEngineClassIsFoundByItsNumber()
        {
            Assert.AreEqual(typeof(CapsuleCollider2D), m_Types.OfClass(70));
        }

        [Test]
        public void ThenAScriptOfTheSameNameIsNotTakenForIt()
        {
            Assert.AreEqual(typeof(TextAsset), m_Types.OfClass(49));
        }

        [Test]
        public void ThenAnEngineClassWithNoTypeHasNone()
        {
            Assert.IsNull(m_Types.OfClass(115));
        }

        [Test]
        public void ThenANumberUnityDoesNotKnowFailsTheBuild()
        {
            Assert.Throws<BuildFailedException>(() => m_Types.OfClass(int.MaxValue));
        }

        [Test]
        public void ThenAScriptIsFoundByItsAsset()
        {
            CharacterDatabaseAsset asset = ScriptableObject.CreateInstance<CharacterDatabaseAsset>();

            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(MonoScript.FromScriptableObject(asset), out string guid, out long fileId);
            UnityEngine.Object.DestroyImmediate(asset);

            Assert.AreEqual(typeof(CharacterDatabaseAsset), m_Types.OfScript(guid, fileId));
        }

        [Test]
        public void ThenAScriptTheProjectLacksHasNoType()
        {
            Assert.IsNull(m_Types.OfScript(Guid.NewGuid().ToString("N"), 11500000));
        }
    }
}
