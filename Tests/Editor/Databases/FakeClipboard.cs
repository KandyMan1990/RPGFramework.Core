using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>A clipboard of its own, so a test leaves the system's alone.</summary>
    internal sealed class FakeClipboard : IClipboard
    {
        private string m_Text;

        internal FakeClipboard()
        {
            m_Text = string.Empty;
        }

        string IClipboard.Text
        {
            get => m_Text;
            set => m_Text = value;
        }
    }
}
