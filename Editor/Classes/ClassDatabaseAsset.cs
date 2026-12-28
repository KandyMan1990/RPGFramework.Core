using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The game's classes as an author writes them, which its characters name. Never part of a build: its inspector's Export
    /// writes them to a file in StreamingAssets, which Core reads as the game starts, so a changed class is a redeployed
    /// file. A project has one, or none where no one gains a level.
    /// </summary>
    [CreateAssetMenu(menuName = "RPG Framework/Core/Class Database", fileName = "Class Database")]
    internal sealed class ClassDatabaseAsset : ScriptableObject
    {
        internal const string CLASSES = nameof(m_Classes);

        [SerializeField, Tooltip("The game's classes")]
        private ClassEntry[] m_Classes = Array.Empty<ClassEntry>();

        internal IReadOnlyList<ClassEntry> Classes => m_Classes;
    }
}
