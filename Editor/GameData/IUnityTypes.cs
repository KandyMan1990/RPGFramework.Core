using System;

namespace RPGFramework.Core.Editor
{
    /// <summary>What a type is, from how the manifest of an asset bundle names it.</summary>
    internal interface IUnityTypes
    {
        /// <summary>The type of the script an asset holds, or null where the project no longer has it.</summary>
        /// <param name="guid">The asset's GUID.</param>
        /// <param name="fileId">Which of the asset's objects the script is, as a DLL holds several.</param>
        Type OfScript(string guid, long fileId);

        /// <summary>The C# type of one of the engine's own classes, or null where it has none.</summary>
        /// <param name="number">Unity's number for the class, 70 for a CapsuleCollider2D.</param>
        Type OfClass(int number);
    }
}
