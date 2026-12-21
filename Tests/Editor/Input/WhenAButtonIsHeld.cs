using NUnit.Framework;
using RPGFramework.Core.Input;
using RPGFramework.DI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RPGFramework.Core.Tests.Input
{
    /// <summary>Confirm held down while a module's input is on, cancel not.</summary>
    internal sealed class WhenAButtonIsHeld
    {
        private InputTestFixture m_InputSystem;
        private Keyboard         m_Keyboard;
        private InputActionAsset m_Actions;
        private GameObject       m_Holder;
        private InputAdapter     m_Adapter;

        [SetUp]
        public void SetUp()
        {
            m_InputSystem = new InputTestFixture();
            m_InputSystem.Setup();

            m_Keyboard = InputSystem.AddDevice<Keyboard>();
            m_Actions  = ScriptableObject.CreateInstance<InputActionAsset>();

            InputActionMap map = m_Actions.AddActionMap("Field");
            map.AddAction(CoreActions.CONFIRM, InputActionType.Button, "<Keyboard>/e");
            map.AddAction(CoreActions.CANCEL, InputActionType.Button, "<Keyboard>/escape");

            m_Actions.Enable();

            m_Holder  = new GameObject("Input");
            m_Adapter = m_Holder.AddComponent<InputAdapter>();

            SerializedObject adapter = new SerializedObject(m_Adapter);
            adapter.FindProperty("m_Actions").objectReferenceValue = m_Actions;
            adapter.FindProperty("m_Map").stringValue              = "Field";
            adapter.ApplyModifiedPropertiesWithoutUndo();

            IInputRouter router    = new InputRouter();
            IDIContainer container = new DIContainer();

            router.Push(new RecordingInputContext(true));
            container.BindSingletonFromInstance(router);
            ((IDIResolver)container).InjectInto(m_Adapter);

            m_Adapter.Enable();

            m_InputSystem.Press(m_Keyboard.eKey);
        }

        [TearDown]
        public void TearDown()
        {
            m_Adapter.Disable();

            Object.DestroyImmediate(m_Holder);
            Object.DestroyImmediate(m_Actions);

            m_InputSystem.TearDown();
        }

        [Test]
        public void ThenItIsHeld()
        {
            Assert.IsTrue(m_Adapter.IsHeld(CoreActions.Confirm));
        }

        [Test]
        public void ThenTheOtherIsNot()
        {
            Assert.IsFalse(m_Adapter.IsHeld(CoreActions.Cancel));
        }

        [Test]
        public void ThenItIsNotOnceLetGo()
        {
            m_InputSystem.Release(m_Keyboard.eKey);

            Assert.IsFalse(m_Adapter.IsHeld(CoreActions.Confirm));
        }

        [Test]
        public void ThenNothingIsHeldWhileInputIsOff()
        {
            m_Adapter.Disable();

            Assert.IsFalse(m_Adapter.IsHeld(CoreActions.Confirm));
        }
    }
}
