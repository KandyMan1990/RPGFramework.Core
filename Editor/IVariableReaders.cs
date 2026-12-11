using RPGFramework.Core.Memory;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// What in a package reads a variable of the Variable Map — a field's script, a menu layout, a scenario — so Delete
    /// can say what will find nothing once it is gone. Found by type, so each needs a public parameterless constructor.
    /// </summary>
    public interface IVariableReaders
    {
        /// <summary>
        /// Each thing in the package reading the variable, as Delete lists it after "is read by":
        /// <c>the field TestField1's script Shopkeeper.Talk</c>; none where nothing does.
        /// </summary>
        /// <param name="map">The map it is declared in, for what names its own map, as a scenario does.</param>
        /// <param name="variableName">Its name, as scripts and layouts write it.</param>
        /// <param name="variableId">Its permanent id, unique within <paramref name="map" />, as saves and anything else holding it by id know it.</param>
        string[] ReadersOf(VariableMapAsset map, string variableName, uint variableId);
    }
}
