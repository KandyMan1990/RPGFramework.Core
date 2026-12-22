using RPGFramework.Core.Input;
using UnityEngine.TextCore.Text;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>A game of one action, Confirm, on a button called what the test says and drawn with the icon it says, if any.</summary>
    internal sealed class FakeButtonNames : IButtonNames
    {
        private readonly string m_Confirm;
        private readonly string m_Icon;

        internal FakeButtonNames(string confirm, string icon = null)
        {
            m_Confirm = confirm;
            m_Icon    = icon;
        }

        bool IButtonNames.TryGetName(string button, out string name)
        {
            name = m_Confirm;

            return button == "Confirm";
        }

        bool IButtonNames.TryGetIcon(string button, SpriteAsset icons, out string icon)
        {
            icon = m_Icon;

            return button == "Confirm" && m_Icon != null;
        }
    }
}
