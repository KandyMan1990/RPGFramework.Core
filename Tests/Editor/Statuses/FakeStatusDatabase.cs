using System.Collections.Generic;
using RPGFramework.Core.Databases;
using UnityEngine;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>
    /// The statuses given, none with an icon. The usual four: Poison and Blind, which stop nothing, Silence, which stops
    /// casting, and Zombie, which refuses healing.
    /// </summary>
    internal sealed class FakeStatusDatabase : IStatusDatabase
    {
        internal const ulong POISON  = 0x90150;
        internal const ulong BLIND   = 0xB11D;
        internal const ulong SILENCE = 0x51E7;
        internal const ulong ZOMBIE  = 0x20B1E;

        private readonly StatusDefinition[] m_Statuses;

        internal FakeStatusDatabase(params StatusDefinition[] statuses)
        {
            m_Statuses = statuses;
        }

        internal static FakeStatusDatabase Usual()
        {
            return new FakeStatusDatabase(Status(POISON, false, false), Status(BLIND, false, false), Status(SILENCE, false, true), Status(ZOMBIE, true, false));
        }

        internal static StatusDefinition Status(ulong status, bool refusesHealing, bool stopsCasting)
        {
            return new StatusDefinition(status, 0, refusesHealing, stopsCasting, 0f, 0, 0, 0);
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

        Sprite IStatusDatabase.GetIcon(ulong status) => null;
    }
}
