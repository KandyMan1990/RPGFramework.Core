using RPGFramework.Core.Memory;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The paths a variable map lists its values by, as scripts write them: an index left out where there is one
    /// element — <c>Money</c>, <c>Hero.Level</c> — and written where there are several — <c>Party[2]</c>,
    /// <c>Roster[3].Stats[1]</c>. For tooling's labels and tokens; a path with every index written is
    /// <see cref="VariablePath" />'s.
    /// </summary>
    public interface IListedVariablePaths
    {
        /// <summary>
        /// An element of something holding <paramref name="count" />: its name alone where there is one, else with its
        /// index — <c>Money</c>, <c>Party[2]</c>, a record's <c>Stats[1]</c>.
        /// </summary>
        string Of(string name, int count, int index);

        /// <summary>An element of <paramref name="variable" />: <c>Money</c>, <c>Party[2]</c>, <c>Hero</c>.</summary>
        string Of(VariableDefinition variable, int index);

        /// <summary>
        /// An element of a field of one of <paramref name="variable" />'s records: <c>Hero.Level</c>,
        /// <c>Roster[3].Level</c>, <c>Roster[3].Stats[1]</c>.
        /// </summary>
        string Of(VariableDefinition variable, int index, VariableRecordField field, int fieldIndex);
    }
}
