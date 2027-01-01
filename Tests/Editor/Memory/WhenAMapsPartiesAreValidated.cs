using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Tests.Memory
{
    /// <summary>A party of three beside parties waiting of a given size.</summary>
    internal sealed class WhenAMapsPartiesAreValidated
    {
        [TestCase(1)]
        [TestCase(3)]
        public void ThenAnyNumberOfThePartysSizeIsAccepted(int parties)
        {
            Assert.IsEmpty(Validation.Problems(Map(parties, 3)));
        }

        [TestCase(2)]
        [TestCase(4)]
        public void ThenAnotherSizeIsRefused(int size)
        {
            Assert.AreEqual(1, Validation.Problems(Map(2, size)).Length);
        }

        private static IVariableMap Map(int parties, int size)
        {
            return new TestVariableMap().Add(CoreVariables.PARTY, MemoryBank.Persistent, VariableWidth.Byte, 0, CoreVariables.EMPTY_PARTY_SLOT, 3)
                                        .AddParties(3, parties, size);
        }
    }
}
