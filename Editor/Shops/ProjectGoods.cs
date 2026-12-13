using System;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;

namespace RPGFramework.Core.Editor
{
    /// <summary>Every <see cref="IGoodsNames" /> in the project, Core's first, then a game's by name.</summary>
    internal static class ProjectGoods
    {
        internal static IGoodsNames[] Find()
        {
            IGoodsNames[] goods = RequiredVariables.CreateAll<IGoodsNames>();

            Sort(goods);

            return goods;
        }

        internal static void Sort(IGoodsNames[] goods)
        {
            Array.Sort(goods, Compare);
        }

        private static int Compare(IGoodsNames first, IGoodsNames second)
        {
            int firstPlace  = PlaceOf(first.Source);
            int secondPlace = PlaceOf(second.Source);

            return firstPlace != secondPlace ? firstPlace.CompareTo(secondPlace) : string.CompareOrdinal(first.Source, second.Source);
        }

        private static int PlaceOf(string source)
        {
            switch (source)
            {
                case GoodsSources.ITEMS:
                    return 0;
                case GoodsSources.EQUIPMENT:
                    return 1;
                case GoodsSources.SPELLS:
                    return 2;
                default:
                    return 3;
            }
        }
    }
}
