using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Core.StreamingAssets;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>Reads the statuses' file into the status database, once, as Core starts and before the game's own start-up.</summary>
    internal interface IStatusDatabaseLoader
    {
        Task LoadAsync();
    }

    /// <summary>
    /// The statuses a status file holds, none until it is loaded, so whatever Core or the game makes before then can hold the
    /// database already. Its icons are destroyed as the game ends.
    /// </summary>
    internal sealed class StatusDatabase : IStatusDatabase, IStatusDatabaseLoader, IDisposable
    {
        private readonly IStreamingAssetLoader m_StreamingAssets;
        private readonly string                m_Location;

        private StatusDefinition[] m_Statuses;
        private DeclaredIcons      m_Icons;

        internal StatusDatabase(IStreamingAssetLoader streamingAssets, string location)
        {
            m_StreamingAssets = streamingAssets;
            m_Location        = location;
            m_Statuses        = Array.Empty<StatusDefinition>();
            m_Icons           = null;
        }

        IReadOnlyList<StatusDefinition> IStatusDatabase.Statuses => m_Statuses;

        bool IStatusDatabase.TryGetDefinition(ulong status, out StatusDefinition definition)
        {
            for (int i = 0; i < m_Statuses.Length; i++)
            {
                if (m_Statuses[i].Status == status)
                {
                    definition = m_Statuses[i];
                    return true;
                }
            }

            definition = null;
            return false;
        }

        Sprite IStatusDatabase.GetIcon(ulong status) => m_Icons?.GetIcon(status);

        async Task IStatusDatabaseLoader.LoadAsync()
        {
            byte[] file = await m_StreamingAssets.LoadAsync(m_Location);

            if (file == null)
            {
                return;
            }

            m_Statuses = StatusFile.Read(file, out m_Icons);
        }

        void IDisposable.Dispose()
        {
            m_Icons?.DestroyIcons();
        }
    }
}
