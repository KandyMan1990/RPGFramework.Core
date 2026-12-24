using System;
using System.Threading.Tasks;
using RPGFramework.Localisation;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>The sheets loaded, in which every key's text is the key in angle brackets.</summary>
    internal sealed class FakeLocalisation : ILocalisationService
    {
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

        bool ILocalisationService.IsLoaded(string sheetName) => throw new NotSupportedException();

        void ILocalisationService.UnloadLocalisationData(string sheetName) => throw new NotSupportedException();

        void ILocalisationService.UnloadLocalisationData(string[] sheetNames) => throw new NotSupportedException();

        void ILocalisationService.UnloadAllLocalisationData() => throw new NotSupportedException();

        string ILocalisationService.Get(string key) => $"<{key}>";

        string ILocalisationService.Get(ulong key) => throw new NotSupportedException();

        bool ILocalisationService.TryGet(string key, out string value) => throw new NotSupportedException();

        bool ILocalisationService.TryGet(ulong key, out string value) => throw new NotSupportedException();
    }
}
