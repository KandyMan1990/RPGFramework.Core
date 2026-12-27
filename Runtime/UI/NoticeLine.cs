using System.Collections.Generic;
using RPGFramework.Core.Store;
using UnityEngine.UIElements;

namespace RPGFramework.Core.UI
{
    /// <summary>
    /// A line at the top of the screen that waits for no one: an item received, a page added. One is on screen at a time, for
    /// the game's <see cref="INoticeStore.Seconds" />, and one asked for while another shows comes after it. The module adds
    /// it, and ticks it while a line's time should count; a game restyles its frame through its <c>rpg-notice-line</c> class
    /// and its words through <c>rpg-notice-line-text</c>, which Core's shared styles place and size.
    /// </summary>
    public sealed class NoticeLine : VisualElement
    {
        private const string USS_CLASS      = "rpg-notice-line";
        private const string TEXT_USS_CLASS = "rpg-notice-line-text";

        private readonly IMarkupService     m_Markup;
        private readonly INoticeStore       m_Notices;
        private readonly Queue<MarkupLabel> m_ToCome;

        private MarkupLabel m_Shown;
        private float       m_SecondsLeft;

        public NoticeLine(IMarkupService markup, INoticeStore notices)
        {
            m_Markup      = markup;
            m_Notices     = notices;
            m_ToCome      = new Queue<MarkupLabel>();
            m_Shown       = null;
            m_SecondsLeft = 0f;

            name           = "NoticeLine";
            pickingMode    = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.display  = DisplayStyle.None;

            AddToClassList(USS_CLASS);
        }

        /// <summary>
        /// Shows a line, or keeps it for after those asked for before it. Its words are read now, so the sheets they are in
        /// need not stay loaded until its turn.
        /// </summary>
        /// <param name="notice">Its text as written, commands and all.</param>
        /// <param name="subject">What <c>{Name}</c> shows, an item's name or a page's title; null for nothing.</param>
        /// <param name="amount">The number <c>{Amount}</c> shows.</param>
        public void Show(string notice, string subject, long amount)
        {
            MarkupLabel line = new MarkupLabel();

            line.name        = "Text";
            line.pickingMode = PickingMode.Ignore;

            line.AddToClassList("rpg-ui-label");
            line.AddToClassList(TEXT_USS_CLASS);

            m_Markup.Attach(line);
            line.ShowNotice(notice, subject, amount, 0);
            m_ToCome.Enqueue(line);

            if (m_Shown == null)
            {
                ShowNext();
            }
        }

        /// <summary>Takes the line off, and forgets those still to come.</summary>
        public void HideAll()
        {
            m_ToCome.Clear();
            ShowNext();
        }

        /// <summary>Counts <paramref name="deltaTime" /> off the line showing, in seconds of real time, the next following it.</summary>
        public void Tick(float deltaTime)
        {
            if (m_Shown == null)
            {
                return;
            }

            m_SecondsLeft -= deltaTime;

            if (m_SecondsLeft <= 0f)
            {
                ShowNext();
            }
        }

        private void ShowNext()
        {
            m_Shown?.RemoveFromHierarchy();

            if (!m_ToCome.TryDequeue(out m_Shown))
            {
                style.display = DisplayStyle.None;

                return;
            }

            m_SecondsLeft = m_Notices.Seconds;
            style.display = DisplayStyle.Flex;

            Add(m_Shown);
            BringToFront();
        }
    }
}
