using System;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// On an <see cref="IGameDataSection" /> whose content lays itself out over its whole tab, scrolling where it needs
    /// to, as the Fields tab's does: alone in its tab, it is given the tab's full height rather than a page that scrolls.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class GameDataFillsTabAttribute : Attribute
    {
    }
}
