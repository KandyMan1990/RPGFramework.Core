using UnityEngine.InputSystem;

namespace RPGFramework.Core.Tests.Input
{
    /// <summary>
    /// The Input System's test fixture, leaving none of UI Toolkit's listeners on the player's own devices. Its Setup clears
    /// the project-wide actions, so UI Toolkit listens to those devices with actions of its own, whose memory goes as the
    /// test's devices arrive: a mouse moved before the next test, or after this one, then throws. Removing a device takes
    /// its listeners with it, and the actions still enabled listen again as it is added back.
    /// </summary>
    internal sealed class PlayModeInputFixture : InputTestFixture
    {
        public override void TearDown()
        {
            base.TearDown();

            InputDevice[] devices = InputSystem.devices.ToArray();

            for (int i = 0; i < devices.Length; i++)
            {
                InputSystem.RemoveDevice(devices[i]);
                InputSystem.AddDevice(devices[i]);
            }
        }
    }
}
