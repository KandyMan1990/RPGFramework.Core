namespace RPGFramework.Core.Memory
{
    /// <summary>
    /// The path of one of a variable's values, as scripts write it and a save's preview reads it: an array's element by
    /// its index in brackets, and a record's field after a full stop — <c>Party[2]</c>, <c>Roster[3].Level</c>, and a
    /// field's own element as an element of that, <c>Roster[3].Stats[1]</c>. Every index given is written; how the map
    /// lists its values, an index left out where there is one element, is tooling's, Core's editor's
    /// <c>IListedVariablePaths</c>.
    /// </summary>
    public static class VariablePath
    {
        /// <summary>An element of an array: <c>Party[2]</c>.</summary>
        public static string Element(string variable, int index) => $"{variable}[{index}]";

        /// <summary>A field of a record, named by its path: <c>Hero.Level</c>, <c>Roster[3].Level</c>.</summary>
        public static string Field(string record, string field) => $"{record}.{field}";

        /// <summary>A field of an element of an array of records: <c>Roster[3].Level</c>.</summary>
        public static string Field(string variable, int index, string field)
        {
            string record = Element(variable, index);

            return Field(record, field);
        }
    }
}
