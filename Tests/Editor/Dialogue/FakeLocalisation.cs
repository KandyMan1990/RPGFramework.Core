using System;
using System.Threading.Tasks;
using RPGFramework.Hashing;
using RPGFramework.Localisation;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>The sheets loaded, in which every key's text is the key in angle brackets: any asked for by name, and those given by hash.</summary>
    internal sealed class FakeLocalisation : ILocalisationService
    {
        private readonly string[] m_Keys;

        internal FakeLocalisation(params string[] keys)
        {
            m_Keys = keys;
        }

        event Action<string> ILocalisationService.OnLanguageChanged
        {
            add { }
            remove { }
        }

        string ILocalisationService.CurrentLanguage => "fr-FR";

        Task ILocalisationService.InitialiseAsync() => throw new NotSupportedException();

        Task ILocalisationService.SetCurrentLanguage(string language) => throw new NotSupportedException();

        Task<string[]> ILocalisationService.GetAllLanguages() => throw new NotSupportedException();

        Task ILocalisationService.LoadNewLocalisationDataAsync(string sheetName) => throw new NotSupportedException();

        Task ILocalisationService.LoadNewLocalisationDataAsync(string[] sheetNames) => throw new NotSupportedException();

        Task ILocalisationService.LoadNewLocalisationDataAsync(ulong[] sheets) => throw new NotSupportedException();

        bool ILocalisationService.IsLoaded(string sheetName) => throw new NotSupportedException();

        bool ILocalisationService.IsLoaded(ulong sheet) => throw new NotSupportedException();

        void ILocalisationService.UnloadLocalisationData(string sheetName) => throw new NotSupportedException();

        void ILocalisationService.UnloadLocalisationData(string[] sheetNames) => throw new NotSupportedException();

        void ILocalisationService.UnloadLocalisationData(ulong[] sheets) => throw new NotSupportedException();

        void ILocalisationService.UnloadAllLocalisationData() => throw new NotSupportedException();

        string ILocalisationService.Get(string key) => $"<{key}>";

        string ILocalisationService.Get(ulong key) => $"<{Array.Find(m_Keys, candidate => Fnv1a64.Hash(candidate) == key)}>";

        bool ILocalisationService.TryGet(string key, out string value) => throw new NotSupportedException();

        bool ILocalisationService.TryGet(ulong key, out string value) => throw new NotSupportedException();
    }
}
