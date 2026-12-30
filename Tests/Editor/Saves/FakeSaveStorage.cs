using System;
using System.Collections.Generic;
using RPGFramework.Core.SaveData;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>
    /// Save storage held in memory, each file written a minute after the last, refusing what a disk may refuse as it is told
    /// to.
    /// </summary>
    internal sealed class FakeSaveStorage : ISaveStorage
    {
        private readonly Dictionary<string, byte[]>   m_Files;
        private readonly Dictionary<string, DateTime> m_Written;

        private DateTime m_Now;

        internal FakeSaveStorage(params string[] fileNames)
        {
            m_Files        = new Dictionary<string, byte[]>();
            m_Written      = new Dictionary<string, DateTime>();
            m_Now          = DateTime.MinValue;
            Writes         = 0;
            RefusesWrites  = false;
            RefusesDeletes = false;
            Unreadable     = null;

            for (int i = 0; i < fileNames.Length; i++)
            {
                Put(fileNames[i], Array.Empty<byte>());
            }
        }

        internal int Count => m_Files.Count;

        /// <summary>How many times a file has been written.</summary>
        internal int Writes { get; private set; }

        internal bool RefusesWrites { get; set; }

        internal bool RefusesDeletes { get; set; }

        /// <summary>The name of a file that cannot be read; null for none.</summary>
        internal string Unreadable { get; set; }

        string[] ISaveStorage.GetFileNames()
        {
            string[] names = new string[m_Files.Count];

            m_Files.Keys.CopyTo(names, 0);

            return names;
        }

        bool ISaveStorage.Exists(string fileName)
        {
            bool exists = m_Files.ContainsKey(fileName);

            return exists;
        }

        bool ISaveStorage.TryRead(string fileName, out byte[] bytes)
        {
            bytes = null;

            return fileName != Unreadable && m_Files.TryGetValue(fileName, out bytes);
        }

        bool ISaveStorage.TryWrite(string fileName, byte[] bytes)
        {
            if (RefusesWrites)
            {
                return false;
            }

            Put(fileName, bytes);
            Writes++;

            return true;
        }

        bool ISaveStorage.TryDelete(string fileName)
        {
            return !RefusesDeletes && m_Files.Remove(fileName);
        }

        DateTime ISaveStorage.GetLastWriteTime(string fileName)
        {
            DateTime written = m_Written[fileName];

            return written;
        }

        private void Put(string fileName, byte[] bytes)
        {
            m_Files[fileName]   = bytes;
            m_Written[fileName] = m_Now;

            m_Now = m_Now.AddMinutes(1);
        }
    }
}
