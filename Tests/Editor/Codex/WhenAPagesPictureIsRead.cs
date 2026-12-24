using ItemAuthoring = RPGFramework.Core.Tests.Databases.ItemAuthoring;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>
    /// The usual codex exported with one picture alone in a paragraph of the Arrival's and above the text of one of the
    /// Slime's, whose own picture it is too.
    /// </summary>
    internal sealed class WhenAPagesPictureIsRead
    {
        private Sprite               m_Picture;
        private CodexDatabaseAsset   m_Asset;
        private ICodexDatabase       m_Database;
        private CodexEntryDefinition m_Arrival;
        private CodexEntryDefinition m_Slime;

        [SetUp]
        public void SetUp()
        {
            m_Picture = ItemAuthoring.Icon();
            m_Asset   = CodexAuthoring.Usual();

            CodexAuthoring.AddPicture(m_Asset, CodexAuthoring.ARRIVAL, string.Empty, m_Picture);
            CodexAuthoring.AddPicture(m_Asset, CodexAuthoring.SLIME, CodexAuthoring.SLIME_TEXT, m_Picture);
            CodexAuthoring.SetPicture(m_Asset, CodexAuthoring.SLIME, m_Picture);

            m_Database = CodexAuthoring.Exported(m_Asset);
            m_Arrival  = CodexAuthoring.Entry(m_Database, CodexAuthoring.ARRIVAL);
            m_Slime    = CodexAuthoring.Entry(m_Database, CodexAuthoring.SLIME);
        }

        [TearDown]
        public void TearDown()
        {
            m_Database.Dispose();
            Object.DestroyImmediate(m_Asset);
            ItemAuthoring.Destroy(m_Picture);
        }

        [Test]
        public void ThenAPictureAloneCanBeExported()
        {
            Assert.That(CodexExport.Problems(m_Asset, CodexAuthoring.Map(), new Tooling.EveryKey()), Is.Empty);
        }

        [Test]
        public void ThenItComesBack()
        {
            Sprite picture = m_Database.GetPicture(m_Arrival.Paragraphs[1]);

            Assert.That(picture.rect.size, Is.EqualTo(new Vector2(4f, 2f)));
        }

        [Test]
        public void ThenAPictureAloneHasNoText()
        {
            Assert.That(m_Arrival.Paragraphs[1].TextKey, Is.EqualTo(0UL));
        }

        [Test]
        public void ThenAParagraphWithNoneHasNone()
        {
            Assert.IsNull(m_Database.GetPicture(m_Arrival.Paragraphs[0]));
        }

        [Test]
        public void ThenParagraphsShowingOnePictureShareIt()
        {
            Assert.AreSame(m_Database.GetPicture(m_Arrival.Paragraphs[1]), m_Database.GetPicture(m_Slime.Paragraphs[2]));
        }

        [Test]
        public void ThenItIsGoneOnceLetGo()
        {
            Sprite picture = m_Database.GetPicture(m_Arrival.Paragraphs[1]);

            m_Database.ReleasePictures(m_Arrival);

            Assert.IsTrue(picture == null);
        }

        [Test]
        public void ThenItIsMadeAgainAfterItIsLetGo()
        {
            m_Database.GetPicture(m_Arrival.Paragraphs[1]);
            m_Database.ReleasePictures(m_Arrival);

            Assert.That(m_Database.GetPicture(m_Arrival.Paragraphs[1]).rect.size, Is.EqualTo(new Vector2(4f, 2f)));
        }

        [Test]
        public void ThenAnEntrysOwnPictureIsKept()
        {
            Sprite own = m_Database.GetPicture(m_Slime.Entry);

            m_Database.GetPicture(m_Slime.Paragraphs[2]);
            m_Database.ReleasePictures(m_Slime);

            Assert.IsFalse(own == null);
        }

        [Test]
        public void ThenItGoesWithTheCodex()
        {
            Sprite picture = m_Database.GetPicture(m_Arrival.Paragraphs[1]);

            m_Database.Dispose();

            Assert.IsTrue(picture == null);
        }
    }
}
