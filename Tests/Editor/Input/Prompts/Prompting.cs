using RPGFramework.Core.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace RPGFramework.Core.Tests.Input.Prompts
{
    /// <summary>
    /// A game whose field confirms on E or a pad's south button, opens its menu on Q alone and moves by four keys or a
    /// stick, whose battle confirms on F, and which points with a mouse; a player on the Input System's test keyboard; and
    /// the names its messages give its buttons.
    /// </summary>
    internal sealed class Prompting
    {
        private readonly InputTestFixture     m_Input;
        private readonly InputActionAsset     m_Actions;
        private readonly IButtonPromptService m_Service;

        private int m_Changes;

        internal Prompting()
        {
            m_Input = new InputTestFixture();
            m_Input.Setup();

            Keyboard = InputSystem.AddDevice<Keyboard>();

            m_Actions = MakeActions();
            m_Actions.Enable();

            m_Service           =  new ButtonPromptService(new FixedActions(m_Actions));
            m_Service.OnChanged += () => m_Changes++;
        }

        internal Keyboard Keyboard { get; }

        internal InputTestFixture Input => m_Input;

        /// <summary>How many times the names shown were said to be out of date, since <see cref="ForgetChanges" />.</summary>
        internal int Changes => m_Changes;

        internal void ForgetChanges()
        {
            m_Changes = 0;
        }

        /// <summary>What a message calls the button, or null where it names no action.</summary>
        internal string NameOf(string button)
        {
            return m_Service.TryGetName(button, out string name) ? name : null;
        }

        /// <summary>The icon a message drawn with <paramref name="icons" /> shows for the button, or null where it names it.</summary>
        internal string IconOf(string button, ButtonSprites icons)
        {
            return m_Service.TryGetIcon(button, icons.Asset, out string icon) ? icon : null;
        }

        internal void Press(ButtonControl button)
        {
            m_Input.Press(button);
            m_Input.Release(button);
        }

        internal void StopInput(string map)
        {
            m_Actions.FindActionMap(map).Disable();
        }

        internal void Destroy()
        {
            m_Service.Dispose();
            m_Actions.Disable();
            Object.DestroyImmediate(m_Actions);
            m_Input.TearDown();
        }

        private static InputActionAsset MakeActions()
        {
            InputActionAsset actions = ScriptableObject.CreateInstance<InputActionAsset>();
            InputActionMap   field   = actions.AddActionMap("Field");
            InputActionMap   battle  = actions.AddActionMap("Battle");
            InputActionMap   ui      = actions.AddActionMap("UI");

            InputAction confirm = field.AddAction("Confirm", InputActionType.Button, "<Keyboard>/e");
            confirm.AddBinding("<Gamepad>/buttonSouth");

            field.AddAction("Menu", InputActionType.Button, "<Keyboard>/q");

            InputAction movement = field.AddAction("Movement", InputActionType.PassThrough, expectedControlLayout: "Vector2");
            movement.AddCompositeBinding("2DVector").With("up", "<Keyboard>/w").With("down", "<Keyboard>/s").With("left", "<Keyboard>/a").With("right", "<Keyboard>/d");
            movement.AddBinding("<Gamepad>/leftStick");

            battle.AddAction("Confirm", InputActionType.Button, "<Keyboard>/f");

            ui.AddAction("Point", InputActionType.PassThrough, "<Mouse>/position");

            return actions;
        }
    }
}
