using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Delete on RareWares, which the usual GeneralStore's Tent is on sale for, and on a longer name no shop reads.</summary>
    internal sealed class WhenAShopReadsAVariable
    {
        private const string RARE_WARES_SEEN = "RareWaresSeen";

        private ShopDatabaseAsset m_Shops;
        private VariableMapAsset  m_Map;
        private FakeConfirmDialog m_Dialog;
        private EntryListView     m_List;

        [SetUp]
        public void SetUp()
        {
            m_Shops  = ShopAuthoring.Usual();
            m_Map    = TestVariables.Map(ShopAuthoring.RARE_WARES, RARE_WARES_SEEN);
            m_Dialog = new FakeConfirmDialog(false);
            m_List   = TestVariables.List(m_Map, m_Dialog, new ShopVariableReaders(new[] { m_Shops }));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Shops);
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenDeletingItNamesTheShop()
        {
            m_List.Choose(0);
            m_List.Remove();

            StringAssert.Contains("RareWares is read by the shop GeneralStore's Items/Tent", m_Dialog.Message);
        }

        [Test]
        public void ThenALongerNameIsNotRead()
        {
            m_List.Choose(1);
            m_List.Remove();

            StringAssert.DoesNotContain("read by", m_Dialog.Message);
        }
    }
}
