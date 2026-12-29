using System;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A project with one script, a type nested in another, and an engine with two classes, one with no C# type.</summary>
    internal sealed class FakeUnityTypes : IUnityTypes
    {
        internal const string GUID         = "b88614281953945d2936b346b905db57";
        internal const long   FILE_ID      = 11500000;
        internal const int    TYPED_CLASS  = 70;
        internal const int    NATIVE_CLASS = 115;

        internal static Type Script => typeof(Nested);
        internal static Type Engine => typeof(Version);

        Type IUnityTypes.OfScript(string guid, long fileId)
        {
            return guid == GUID && fileId == FILE_ID ? Script : null;
        }

        Type IUnityTypes.OfClass(int number)
        {
            return number == TYPED_CLASS ? Engine : null;
        }

        private sealed class Nested
        {
        }
    }
}
