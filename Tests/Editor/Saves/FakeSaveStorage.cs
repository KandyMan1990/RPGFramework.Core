using System;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.SaveData;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>Save storage held in memory, each file written a minute after the last.</summary>
    internal sealed class FakeSaveStorage : ISaveStorage
    {
        private readonly Dictionary<string, byte[]>   m_Files;
        private readonly Dictionary<string, DateTime> m_Written;

        private DateTime m_Now;

        internal FakeSaveStorage(params string[] fileNames)
        {
            m_Files   = new Dictionary<string, byte[]>();
            m_Written = new Dictionary<string, DateTime>();
            m_Now     = DateTime.MinValue;
            IsFull    = false;

            for (int i = 0; i < fileNames.Length; i++)
            {
                Put(fileNames[i], Array.Empty<byte>());
            }
        }

        internal int Count => m_Files.Count;

        /// <summary>Whether a write fails, as on a full disk.</summary>
        internal bool IsFull { get; set; }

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

        byte[] ISaveStorage.Read(string fileName)
        {
            byte[] bytes = m_Files[fileName];

            return bytes;
        }

        void ISaveStorage.Write(string fileName, byte[] bytes)
        {
            if (IsFull)
            {
                throw new IOException("The disk is full");
            }

            Put(fileName, bytes);
        }

        void ISaveStorage.Delete(string fileName)
        {
            m_Files.Remove(fileName);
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
