using Xunit;
using Spells.Idioms;


namespace Spells.Tests
{
    public class TestSpell
    {
        [Theory]
        [InlineData(@"_ua4f90ab{9RKfe74c1%dza}fLeNd9f:dbdffaC#f0de09\e.51a9f9f089f8eb.8bf09cda^feb181ad9919+e*dv$9a9Rectb:e1IaZ`dfL9de111x9}0edd0fab0c918cP8-a@^adf88c=1cca/a09c^1ka,G%eJ0B9]g>adbYbFYq*q(V;eoc*f|bPef[eada0e89oe0q1eSc99Y8bcc42o1e_];/adddedcfdeaQRCdefb7)%dbadf1bCfW"
            , "test-salt", null, null, @"3_<{0ef=ecfbfpea9]9Wffcaf)ftbdQaa9Y18ba`a98v1c118s~I8:a-fID8/a9988/c81ffca0Tc1C)ccfbccO;c95kecde(ewUTl9D90cdR]Ta.b;I6'b15neQf1af:_/011Se;1crb9eeE:%d9]80cDEcwU8~e98bSbecfb0b110,49c!1E98e718ffexe)f*Dd79jdeae987a1A|8gb9f0a&99fc1ek80Gd96z9O)ucdNe80?{>ead0~cb3f")]
        [InlineData(@"_ua4f90ab{9RKfe74c1%dza}fLeNd9f:dbdffaC#f0de09\e.51a9f9f089f8eb.8bf09cda^feb181ad9919+e*dv$9a9Rectb:e1IaZ`dfL9de111x9}0edd0fab0c918cP8-a@^adf88c=1cca/a09c^1ka,G%eJ0B9]g>adbYbFYq*q(V;eoc*f|bPef[eada0e89oe0q1eSc99Y8bcc42o1e_];/adddedcfdeaQRCdefb7)%dbadf1bCfW"
            , "another-salt", null, null, @"DEe]9b08DMVDz=Aacba1eq9m1T9b""DLfb98a9801a$90QMd1da)f898daDef@Moadffca0f8h8f0b4E0da8#0'dbfAc`adgf>6109e9R0bQc1018bde1f9b&cdX@f`=8d(9080l10b18V10d08bd11a0a%ae1becvfa-c0?100br02-zTb0Cdc8aOhd1aladfJ0ded0DH]1I99c9b11d)@cBPQedH*8eca""DbK1E1df1fQ\d1ZadeDDdceI&>dmT")]
        [InlineData(@"_ua4f90ab{9RKfe74c1%dza}fLeNd9f:dbdffaC#f0de09\e.51a9f9f089f8eb.8bf09cda^feb181ad9919+e*dv$9a9Rectb:e1IaZ`dfL9de111x9}0edd0fab0c918cP8-a@^adf88c=1cca/a09c^1ka,G%eJ0B9]g>adbYbFYq*q(V;eoc*f|bPef[eada0e89oe0q1eSc99Y8bcc42o1e_];/adddedcfdeaQRCdefb7)%dbadf1bCfW"
            , "test-salt", "", null, @"35370ef3ecfbfpea959Wffcaf2ftbdQaa9Y18ba6a98v1c118s7I83a2fID82a99882c81ffca0Tc1C2ccfbccO3c95kecde2ewUTl9D90cdR5Ta2b3I62b15neQf1af352011Se31crb9eeE32d9580cDEcwU87e98bSbecfb0b110249c21E98e718ffexe2f2Dd79jdeae987a1A78gb9f0a299fc1ek80Gd96z9O2ucdNe80373ead07cb3f")]
        [InlineData(@"C1]e+8ebeM9dcfeca'b+y-8c298{kfm1a05fc0Sf79d8aobn3f<8dcfcdUb00eb0xe1daad9!b(bFeLec[!frc8?c0c;d-01900cebb5Kcec`Yba01ef]c~e'190eb8e"
            , "test-salt", null, 64, @"""xvabLRbdff1bddd8?abb90ededUf0bdw+BKedyco9888;0Q{bna0c/Eb0aDcbDc")]
        [InlineData(@"C1]e+8ebeM9dcfeca'b+y-8c298{kfm1a05fc0Sf79d8aobn3f<8dcfcdUb00eb0xe1daad9!b(bFeLec[!frc8?c0c;d-01900cebb5Kcec`Yba01ef]c~e'190eb8e"
            , "test-salt", "?;", 64, @"2xvabLRbdff1bddd8?abb90ededUf0bdw2BKedyco9888;0Q7bna0c2Eb0aDcbDc")]
        [InlineData(@"1h^0ef89$b1c", "test-salt", null, 1, @"F")]
        [InlineData(@"1h^0ef89$b1c", "test-salt", null, 256, @"F8aeafL9A%aQ0bVl8e11a0daa8tdd'b1b18bbccbfxa}9@dcRq0hfV8aa1X!9dd08eIa0d5eeX0Wde*Qz>cdaaS[k8V880f4Ve00Sb9b$Reb]e0elf98fabe0Sh%8b\(c8af8R151~b0yfcbbnd~~8B%y{5dafe~7C80e8bh5bdfa=aea1f9dun8S~`e9fhc1P9f818e8Zdef8%1mef0Zd88<cbLHK81eeerGM98]e*p!9XNecp;f11RcI1b1~a9")]
        public void GeneratePhrase(string seed, string salt, string enableSymbols, int? phraseLength, string expected)
        {
            var spell = Spell.Create(seed, salt);
            var phrase = spell.With(new Asciinize(enableSymbols));

            if (phraseLength.HasValue)
                phrase = phrase.With(new Abbreviate(phraseLength.Value));
            
            Assert.Equal(phraseLength ?? 256, phrase.Length);
            Assert.Equal(expected, phrase);
        }
    }
}
