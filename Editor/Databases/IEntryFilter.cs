namespace RPGFramework.Core.Editor
{
    /// <summary>A choice beside <see cref="EntryListView" />'s search narrowing what it shows: the variables of one bank.</summary>
    internal interface IEntryFilter
    {
        /// <summary>What can be chosen, by name; the first shows every entry.</summary>
        string[] Choices { get; }

        /// <summary>Whether the entry at <paramref name="index" /> in the array shows under <paramref name="choice" />.</summary>
        bool Shows(int choice, int index);

        /// <summary>Told each choice made, so what is added can follow it.</summary>
        void Choose(int choice);
    }
}
