using System.Collections.Generic;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The names of one kind of goods a shop can sell, for its wares' picker to offer and the shops' export to check:
    /// Core's are the items, the equipment and the spells, and a game's are beside the <c>IGoodsProvider</c> that sells
    /// them. Found by type, so each needs a public parameterless constructor, and made afresh as it is asked, so it reads
    /// the project as it is.
    /// </summary>
    public interface IGoodsNames
    {
        /// <summary>The goods' name, whose hash is their provider's <c>Source</c>: the picker's submenu, as <c>Spells</c>.</summary>
        string Source { get; }

        /// <summary>Every name, each once, in the order the picker offers them, priced or not.</summary>
        IReadOnlyList<string> Names { get; }

        /// <summary>What one of <see cref="Names" /> costs; 0 for one no shop sells, which the picker leaves out.</summary>
        uint GetPrice(string name);
    }
}
