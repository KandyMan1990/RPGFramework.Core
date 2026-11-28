using RPGFramework.Core.Memory;

namespace RPGFramework.Core.Editor
{
    /// <summary>The paths a variable map lists its values by, built on <see cref="VariablePath" />.</summary>
    public sealed class ListedVariablePaths : IListedVariablePaths
    {
        string IListedVariablePaths.Of(string name, int count, int index) => ElementOf(name, count, index);

        string IListedVariablePaths.Of(VariableDefinition variable, int index) => ElementOf(variable.Name, variable.Count, index);

        string IListedVariablePaths.Of(VariableDefinition variable, int index, VariableRecordField field, int fieldIndex)
        {
            string record  = ElementOf(variable.Name, variable.Count, index);
            string element = ElementOf(field.Name, field.Count, fieldIndex);

            return VariablePath.Field(record, element);
        }

        private static string ElementOf(string name, int count, int index) => count == 1 ? name : VariablePath.Element(name, index);
    }
}
