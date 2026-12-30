using System;
using System.IO;
using UnityEngine;

namespace RPGFramework.Core.SaveData
{
    /// <summary>The save and settings files in a folder: the player's data folder, as Core binds it.</summary>
    internal sealed class FileSaveStorage : ISaveStorage
    {
        private const string TEMPORARY_SUFFIX = ".tmp";

        private readonly string m_Folder;

        internal FileSaveStorage(string folder)
        {
            m_Folder = folder;
        }

        string[] ISaveStorage.GetFileNames()
        {
            FileInfo[] files = new DirectoryInfo(m_Folder).GetFiles();
            string[]   names = new string[files.Length];

            for (int i = 0; i < files.Length; i++)
            {
                names[i] = files[i].Name;
            }

            return names;
        }

        bool ISaveStorage.Exists(string fileName)
        {
            bool exists = File.Exists(PathOf(fileName));

            return exists;
        }

        bool ISaveStorage.TryRead(string fileName, out byte[] bytes)
        {
            byte[] read      = null;
            bool   succeeded = Attempt(() => read = File.ReadAllBytes(PathOf(fileName)));

            bytes = read;

            return succeeded;
        }

        bool ISaveStorage.TryWrite(string fileName, byte[] bytes)
        {
            string path      = PathOf(fileName);
            string temporary = path + TEMPORARY_SUFFIX;
            bool   replaces  = File.Exists(path);

            if (Attempt(() => Write(path, temporary, bytes)))
            {
                return true;
            }

            // Windows can lose the old file as the new one is moved over it, and the temporary one is then the only copy.
            if (!replaces || File.Exists(path))
            {
                Attempt(() => File.Delete(temporary));
            }

            return false;
        }

        bool ISaveStorage.TryDelete(string fileName)
        {
            return Attempt(() => File.Delete(PathOf(fileName)));
        }

        DateTime ISaveStorage.GetLastWriteTime(string fileName)
        {
            DateTime written = File.GetLastWriteTime(PathOf(fileName));

            return written;
        }

        // Written beside the file and moved over it, so a write cut short leaves the previous file as it was; and flushed to
        // the disk first, as after a power cut the move could otherwise have outlived the bytes it moved.
        private static void Write(string path, string temporary, byte[] bytes)
        {
            using (FileStream stream = new FileStream(temporary, FileMode.Create, FileAccess.Write))
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);
            }

            if (File.Exists(path))
            {
                File.Replace(temporary, path, null);
            }
            else
            {
                File.Move(temporary, path);
            }
        }

        // A locked or read-only file, or a read-only folder, throws the second, which is not an IOException. Anything else is a
        // mistake of ours, so is thrown.
        private static bool Attempt(Action access)
        {
            try
            {
                access();

                return true;
            }
            catch (IOException exception)
            {
                Debug.LogException(exception);
            }
            catch (UnauthorizedAccessException exception)
            {
                Debug.LogException(exception);
            }

            return false;
        }

        private string PathOf(string fileName)
        {
            string path = Path.Combine(m_Folder, fileName);

            return path;
        }
    }
}
