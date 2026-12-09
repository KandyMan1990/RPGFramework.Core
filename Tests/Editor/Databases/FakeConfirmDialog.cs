using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>A dialog answered as the test says, remembering what it was asked.</summary>
    internal sealed class FakeConfirmDialog : IConfirmDialog
    {
        private readonly bool m_Answer;

        internal FakeConfirmDialog(bool answer)
        {
            m_Answer = answer;
            Asked    = false;
            Message  = string.Empty;
        }

        internal bool Asked { get; private set; }

        internal string Message { get; private set; }

        bool IConfirmDialog.Confirm(string title, string message, string ok)
        {
            Asked   = true;
            Message = message;

            return m_Answer;
        }
    }
}
