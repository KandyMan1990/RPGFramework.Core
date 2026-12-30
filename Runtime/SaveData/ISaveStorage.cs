using System;

namespace RPGFramework.Core.SaveData
{
    /// <summary>
    /// Where the save and settings files are kept: the player's data folder on a desktop, or a platform's own save
    /// storage. Files are named, side by side, and written whole.<br /><br />
    /// A read, a write or a delete it could not carry out, on a full disk say, is logged and answered false, never thrown:
    /// it is no mistake of the game's, and only the storage knows how its platform says so.
    /// </summary>
    internal interface ISaveStorage
    {
        /// <summary>The name of every file it holds, saves or not.</summary>
        string[] GetFileNames();

        bool Exists(string fileName);

        /// <summary>The file's bytes; null and false for one that cannot be read, or is not there.</summary>
        bool TryRead(string fileName, out byte[] bytes);

        /// <summary>Writes the file whole: a write cut short, or one that fails, leaves the file as it was.</summary>
        bool TryWrite(string fileName, byte[] bytes);

        bool TryDelete(string fileName);

        DateTime GetLastWriteTime(string fileName);
    }
}
