#if UNITY_EDITOR
using System.Collections.Generic;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Memory
{
    /// <summary>
    /// A variable something in the framework reads and writes by name, which every game's map must therefore
    /// declare. A new <see cref="VariableMapAsset" /> is created holding them, and exporting refuses a map that
    /// lacks one or declares it at the wrong bank or width.
    /// </summary>
    public readonly struct RequiredVariable
    {
        internal readonly string                Name;
        internal readonly MemoryBank            Bank;
        internal readonly VariableWidth         Width;
        internal readonly string                Description;
        internal readonly ulong                 DefaultValue;
        internal readonly int                   Count;
        internal readonly bool                  CountIsTheGames;
        internal readonly VariableRecordField[] Fields;
        internal readonly string[]              FieldsWithTheGamesCount;

        public RequiredVariable(string        name,
                                MemoryBank    bank,
                                VariableWidth width,
                                string        description,
                                ulong         defaultValue = 0)
        {
            Name            = name;
            Bank            = bank;
            Width           = width;
            Description     = description;
            DefaultValue    = defaultValue;
            Count           = 1;
            CountIsTheGames = false;
            Fields          = null;

            FieldsWithTheGamesCount = null;
        }

        /// <summary>
        /// An array of <paramref name="width" /> values whose length is the game's, added at <paramref name="count" />, every
        /// element at <paramref name="defaultValue" />.
        /// </summary>
        internal RequiredVariable(string name, MemoryBank bank, VariableWidth width, int count, string description, ulong defaultValue)
        {
            Name            = name;
            Bank            = bank;
            Width           = width;
            Description     = description;
            DefaultValue    = defaultValue;
            Count           = count;
            CountIsTheGames = true;
            Fields          = null;

            FieldsWithTheGamesCount = null;
        }

        /// <summary>
        /// <paramref name="count" /> records of <paramref name="fields" />, each field's default zero, read by field name. A
        /// game may add fields of its own, and, when <paramref name="countIsTheGames" />, have any number of records.
        /// </summary>
        public RequiredVariable(string name, MemoryBank bank, VariableRecordField[] fields, int count, bool countIsTheGames, string description)
            : this(name, bank, fields, System.Array.Empty<string>(), count, countIsTheGames, description)
        {
        }

        /// <summary>
        /// As the records above, where the fields named in <paramref name="fieldsWithTheGamesCount" /> may hold any number of
        /// elements, added at the count each declares.
        /// </summary>
        internal RequiredVariable(string                name,
                                  MemoryBank            bank,
                                  VariableRecordField[] fields,
                                  string[]              fieldsWithTheGamesCount,
                                  int                   count,
                                  bool                  countIsTheGames,
                                  string                description)
        {
            Name            = name;
            Bank            = bank;
            Width           = default;
            Description     = description;
            DefaultValue    = 0;
            Count           = count;
            CountIsTheGames = countIsTheGames;
            Fields          = fields;

            FieldsWithTheGamesCount = fieldsWithTheGamesCount;
        }
    }

    /// <summary>
    /// A package's list of the variables it requires. Declared beside the code that uses them, so the names
    /// are written once; the editor finds every implementation with <c>TypeCache</c>, so it needs a public
    /// parameterless constructor.
    /// </summary>
    public interface IRequiredVariables
    {
        /// <summary>
        /// The variables the package's code reads by name, each with the bank, width and default it needs.
        /// </summary>
        IReadOnlyList<RequiredVariable> Variables { get; }
    }

    /// <summary>
    /// A module a new game can begin in, offered as a choice for <see cref="CoreVariables.CURRENT_MODULE" />'s
    /// default. Found the same way as <see cref="IRequiredVariables" />.
    /// </summary>
    public interface IStartModule
    {
        /// <summary>
        /// The module's id, which <see cref="CoreVariables.CURRENT_MODULE" />'s default holds when chosen.
        /// </summary>
        byte ModuleId { get; }

        /// <summary>The name the Variable Map inspector offers it under.</summary>
        string ModuleName { get; }
    }

    /// <summary>
    /// Authoring only. Every <see cref="IRequiredVariables" /> and <see cref="IStartModule" /> in the project,
    /// found by type so a package declares its own without anything having to list it.
    /// </summary>
    internal static class RequiredVariables
    {
        internal static RequiredVariable[] FindAll()
        {
            IRequiredVariables[] sources = CreateAll<IRequiredVariables>();
            int                  count   = 0;

            for (int i = 0; i < sources.Length; i++)
            {
                count += sources[i].Variables.Count;
            }

            RequiredVariable[] required = new RequiredVariable[count];
            int                next     = 0;

            for (int i = 0; i < sources.Length; i++)
            {
                IReadOnlyList<RequiredVariable> variables = sources[i].Variables;

                for (int j = 0; j < variables.Count; j++)
                {
                    required[next++] = variables[j];
                }
            }

            return required;
        }

        /// <summary>The assemblies whose code requires the variable called <paramref name="name" />; none where nothing does.</summary>
        internal static string[] DeclarersOf(string name)
        {
            IRequiredVariables[] sources   = CreateAll<IRequiredVariables>();
            List<string>         declarers = new List<string>();

            for (int i = 0; i < sources.Length; i++)
            {
                IReadOnlyList<RequiredVariable> variables = sources[i].Variables;
                string                          declarer  = sources[i].GetType().Assembly.GetName().Name;

                for (int j = 0; j < variables.Count; j++)
                {
                    if (variables[j].Name == name && !declarers.Contains(declarer))
                    {
                        declarers.Add(declarer);
                    }
                }
            }

            return declarers.ToArray();
        }

        internal static IStartModule[] FindStartModules()
        {
            IStartModule[] startModules = CreateAll<IStartModule>();

            return startModules;
        }

        /// <summary>One of every creatable type implementing <typeparamref name="T" />, as declarations are found.</summary>
        internal static T[] CreateAll<T>()
        {
            UnityEditor.TypeCache.TypeCollection types = UnityEditor.TypeCache.GetTypesDerivedFrom<T>();

            int count = 0;

            for (int i = 0; i < types.Count; i++)
            {
                if (IsCreatable(types[i]))
                {
                    count++;
                }
            }

            T[] instances = new T[count];
            int next      = 0;

            for (int i = 0; i < types.Count; i++)
            {
                System.Type type = types[i];

                if (IsCreatable(type))
                {
                    instances[next++] = (T)System.Activator.CreateInstance(type);
                }
            }

            return instances;
        }

        // A test's fake, made with arguments, is not a declaration.
        private static bool IsCreatable(System.Type type)
        {
            bool isCreatable = !type.IsAbstract && !type.IsInterface && type.GetConstructor(System.Type.EmptyTypes) != null;

            return isCreatable;
        }
    }
}
#endif
