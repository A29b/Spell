using System;
using Xunit;
using Spells.Idioms;


namespace Spells.Tests
{
    public class TestHocusPocus
    {
        [Theory]
        [InlineData("", null)]
        [InlineData("test-salt", null)]
        [InlineData("another-salt", 1)]
        [InlineData("another-salt", 128)]
        [InlineData("another-salt", 1024)]
        [InlineData("another-salt", 2048)]
        public void GenerateByString(string salt, int? seedByteLength)
        {
            Func<Spell> generate = () =>
            {
                return seedByteLength.HasValue
                    ? HocusPocus.Generate(salt, seedByteLength.Value)
                    : HocusPocus.Generate(salt);
            };

            var spell1 = generate();
            var spell2 = generate();

            AssertSpellByHocusPocus(spell1, spell2);
        }

        [Theory]
        [InlineData(new byte[] {}, null)]
        [InlineData(new byte[] { 1, 2, 3 }, null)]
        [InlineData(new byte[] { 1, 2, 3, 4, 5 }, 1)]
        [InlineData(new byte[] { 1, 2, 3, 4, 5 }, 128)]
        [InlineData(new byte[] { 1, 2, 3, 4, 5 }, 1024)]
        [InlineData(new byte[] { 1, 2, 3, 4, 5 }, 2048)]
        public void GenerateByByteArray(byte[] salt, int? seedByteLength)
        {
            Func<Spell> generate = () =>
            {
                return seedByteLength.HasValue
                    ? HocusPocus.Generate(salt, seedByteLength.Value)
                    : HocusPocus.Generate(salt);
            };

            var spell1 = generate();
            var spell2 = generate();

            AssertSpellByHocusPocus(spell1, spell2);
        }

        private void AssertSpellByHocusPocus(Spell spell1, Spell spell2)
        {
            var printablePhrase1 = spell1.With(new Asciinize());
            var printablePhrase2 = spell2.With(new Asciinize());

            Assert.NotNull(spell1.Value);
            Assert.Equal(128, spell1.Value.Length);
            Assert.Equal(256, printablePhrase1.Length);

            Assert.NotEqual(spell1.Value, spell2.Value);
            Assert.NotEqual(printablePhrase1, printablePhrase2);
        }
    }
}
