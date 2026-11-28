using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using RPGFramework.Core.Store;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>
    /// A window told whether a press may finish its typing, as a script tells a channel's: its own choice, or the game's
    /// policy, read as the press comes. Never laid out, as nothing here draws.
    /// </summary>
    internal sealed class WhenAWindowsSkipIsSet
    {
        private Policy          m_Policy;
        private IDialogueWindow m_Window;

        [SetUp]
        public void SetUp()
        {
            m_Policy = new Policy();
            m_Window = new DialogueWindow(new Provider(), m_Policy);
        }

        [Test]
        public void ThenOnPressLetsAPressFinishIt()
        {
            m_Window.SetMessageSkip(MessageSkip.OnPress);

            Assert.IsTrue(m_Window.PressFinishesTyping);
        }

        [Test]
        public void ThenNeverHoldsIt()
        {
            m_Policy.PressFinishesTyping = true;

            m_Window.SetMessageSkip(MessageSkip.Never);

            Assert.IsFalse(m_Window.PressFinishesTyping);
        }

        [Test]
        public void ThenGamesChoiceFollowsTheGame()
        {
            m_Window.SetMessageSkip(MessageSkip.OnPress);
            m_Window.SetMessageSkip(MessageSkip.GamesChoice);

            Assert.IsFalse(m_Window.PressFinishesTyping, "the game's policy, false, was not followed");

            m_Policy.PressFinishesTyping = true;

            Assert.IsTrue(m_Window.PressFinishesTyping, "the game's policy, true, was not followed");
        }

        private sealed class Policy : IMessageSpeedStore
        {
            internal bool PressFinishesTyping;

            internal Policy()
            {
                PressFinishesTyping = false;
            }

            bool IMessageSpeedStore.PressFinishesTyping => PressFinishesTyping;

            float IMessageSpeedStore.GetCharactersPerSecond(float messageSpeed) => 40f;
        }

        private sealed class Provider : IDialogueWindowUIProvider
        {
            VisualTreeAsset IDialogueWindowUIProvider.Get<T>() => null;

            float IDialogueWindowUIProvider.WindowSpeed => 1f;

            DialogueTextStyles IDialogueWindowUIProvider.TextStyles => null;
        }
    }
}
