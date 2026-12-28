using System.Collections.Generic;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// What a picker of goods offers: everything the goods it is made from name, in their order, <c>Items/Potion</c> and
    /// <c>Spells/Mend</c>. One priced 0 is sold by no shop, so a ware's picker leaves it out.
    /// </summary>
    internal sealed class WareChoices
    {
        private readonly List<string> m_Labels;
        private readonly List<string> m_Sources;
        private readonly List<string> m_Names;
        private readonly bool         m_PricedOnly;

        internal WareChoices(IReadOnlyList<IGoodsNames> goods, bool pricedOnly)
        {
            m_Labels     = new List<string>();
            m_Sources    = new List<string>();
            m_Names      = new List<string>();
            m_PricedOnly = pricedOnly;

            for (int i = 0; i < goods.Count; i++)
            {
                Add(goods[i]);
            }
        }

        internal List<string> Labels => m_Labels;

        internal string SourceOf(int choice) => m_Sources[choice];

        internal string NameOf(int choice) => m_Names[choice];

        private void Add(IGoodsNames goods)
        {
            for (int i = 0; i < goods.Names.Count; i++)
            {
                string name = goods.Names[i];

                if (m_PricedOnly && goods.GetPrice(name) == 0)
                {
                    continue;
                }

                m_Labels.Add(ShopWareEntry.LabelOf(goods.Source, name));
                m_Sources.Add(goods.Source);
                m_Names.Add(name);
            }
        }
    }
}
