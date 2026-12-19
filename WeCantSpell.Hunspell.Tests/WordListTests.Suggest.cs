using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

using Shouldly;

using Xunit;

namespace WeCantSpell.Hunspell.Tests;

public partial class WordListTests
{
    public class Suggest : WordListTests
    {
        /// <remarks>
        /// See https://github.com/hunspell/hunspell/issues/1058 .
        /// </remarks>
        [Theory]
        [InlineData("SET UTF-8\nMAXNGRAMSUGS 0\nMAP 1\nMAP a\u00e1\n", "banana")] // MAP and swap of equal letters
        [InlineData("SET UTF-8\nMAXNGRAMSUGS 0\nMAP 1\nMAP a\u00e1\n", "bard")] // only MAP
        [InlineData("SET UTF-8\nMAXNGRAMSUGS 0\n", "banana")] // only swap of equal letters
        public void does_not_suggest_the_given_word(string affixText, string word)
        {
            using var affixStream = new MemoryStream(Encoding.UTF8.GetBytes(affixText));
            using var dictionaryStream = new MemoryStream(Encoding.UTF8.GetBytes("1\n" + word + "\n"));
            var wordList = WordList.CreateFromStreams(dictionaryStream, affixStream);

            wordList.Check(word, TestCancellation).ShouldBeTrue();
            var actual = wordList.Suggest(word, TestCancellation);

            actual.ShouldNotContain(word);
        }

        /// <remarks>
        /// See https://bugs.documentfoundation.org/show_bug.cgi?id=125600 .
        /// </remarks>
        [Fact]
        public void does_not_capitalize_a_suggestion_back_to_the_given_word()
        {
            var wordList = CreateFromText("SET UTF-8\n", "1\nkHz\n");

            wordList.Check("KHz", TestCancellation).ShouldBeTrue("a stem with an inner capital can start a sentence");

            wordList = CreateFromText("SET UTF-8\nKEEPCASE K\n", "1\nkHz/K\n");

            wordList.Check("KHz", TestCancellation).ShouldBeFalse();
            wordList.Suggest("KHz", TestCancellation).ShouldBe(["kHz"]);
        }

        [Fact]
        public async Task does_not_split_again_a_part_whose_input_conversion_adds_a_dash()
        {
            var wordList = await WordList.CreateFromFilesAsync("files/iconvdash.dic", TestCancellation);

            wordList.Suggest("aaaaaa", TestCancellation).ShouldBeEmpty();
        }

        [Fact]
        public void input_conversion_can_not_exceed_the_length_limit()
        {
            var replacement = new string('b', 60);
            var wordList = CreateFromText(
                $"SET UTF-8\nTRY b\nICONV 1\nICONV a {replacement}\n",
                $"2\n{replacement}\n{replacement}{replacement}\n");

            wordList.Check("a", TestCancellation).ShouldBeTrue();
            wordList.Check("aa", TestCancellation).ShouldBeFalse();
            wordList.Check("aa".AsSpan(), TestCancellation).ShouldBeFalse();
            wordList.Suggest("aa", TestCancellation).ShouldBeEmpty();
            wordList.Suggest("aa".AsSpan(), TestCancellation).ShouldBeEmpty();
        }

        private static WordList CreateFromText(string affixText, string dictionaryText)
        {
            using var affixStream = new MemoryStream(Encoding.UTF8.GetBytes(affixText));
            using var dictionaryStream = new MemoryStream(Encoding.UTF8.GetBytes(dictionaryText));
            return WordList.CreateFromStreams(dictionaryStream, affixStream);
        }

        [Fact]
        public void can_ngram_suggest_when_all_word_detail_not_restricted()
        {
            var given = "ord";
            var word = "word";
            var affix = new AffixConfig.Builder()
            {
                NoSuggest = (FlagValue)'B',
            }.Build();
            var wordList = new WordList.Builder(affix).Build();
            wordList.Add(word, FlagSet.Empty, MorphSet.Empty, WordEntryOptions.None);
            wordList.Add(word, FlagSet.Empty, MorphSet.Empty, WordEntryOptions.AliasM);

            var actual = wordList.Suggest(given, TestCancellation);

            actual.ShouldContain("word");
        }

        [Fact]
        public void can_ngram_suggest_when_first_word_detail_restricted()
        {
            var given = "ord";
            var word = "word";
            var affix = new AffixConfig.Builder()
            {
                NoSuggest = (FlagValue)'B',
            }.Build();
            var wordList = new WordList.Builder(affix).Build();
            wordList.Add(word, FlagSet.Create('B'), MorphSet.Empty, WordEntryOptions.None);
            wordList.Add(word, FlagSet.Empty, MorphSet.Empty, WordEntryOptions.None);

            var actual = wordList.Suggest(given, TestCancellation);

            actual.ShouldContain("word");
        }

        [Fact]
        public void can_ngram_suggest_when_last_word_detail_restricted()
        {
            var given = "ord";
            var word = "word";
            var affix = new AffixConfig.Builder()
            {
                NoSuggest = (FlagValue)'B',
            }.Build();
            var wordList = new WordList.Builder(affix).Build();
            wordList.Add(word, FlagSet.Empty, MorphSet.Empty, WordEntryOptions.None);
            wordList.Add(word, FlagSet.Create('B'), MorphSet.Empty, WordEntryOptions.None);

            var actual = wordList.Suggest(given, TestCancellation);

            actual.ShouldContain("word");
        }

        [Fact]
        public void can_ngram_suggest_when_half_details_restricted_group_1()
        {
            var given = "ord";
            var word = "word";
            var affix = new AffixConfig.Builder()
            {
                ForbiddenWord = (FlagValue)'A',
                NoSuggest = (FlagValue)'B',
            }.Build();
            var wordList = new WordList.Builder(affix).Build();
            wordList.Add(word, FlagSet.Empty, MorphSet.Empty, WordEntryOptions.None);
            wordList.Add(word, FlagSet.Create('A'), MorphSet.Empty, WordEntryOptions.None);
            wordList.Add(word, FlagSet.Empty, MorphSet.Empty, WordEntryOptions.AliasM);
            wordList.Add(word, FlagSet.Create('B'), MorphSet.Empty, WordEntryOptions.AliasM);
            wordList.Add(word, FlagSet.Empty, MorphSet.Empty, WordEntryOptions.InitCap);
            wordList.Add(word, FlagSet.Create('B'), MorphSet.Empty, WordEntryOptions.InitCap);

            var actual = wordList.Suggest(given, TestCancellation);

            actual.ShouldContain("word");
        }

        [Fact]
        public void can_ngram_suggest_when_half_details_restricted_group_2()
        {
            var given = "ord";
            var word = "word";
            var affix = new AffixConfig.Builder()
            {
                ForbiddenWord = (FlagValue)'A',
                NoSuggest = (FlagValue)'B',
            }.Build();
            var wordList = new WordList.Builder(affix).Build();
            wordList.Add(word, FlagSet.Empty, MorphSet.Empty, WordEntryOptions.None);
            wordList.Add(word, FlagSet.Empty, MorphSet.Empty, WordEntryOptions.AliasM);
            wordList.Add(word, FlagSet.Create('A'), MorphSet.Empty, WordEntryOptions.None);
            wordList.Add(word, FlagSet.Create('B'), MorphSet.Empty, WordEntryOptions.AliasM);
            wordList.Add(word, FlagSet.Empty, MorphSet.Empty, WordEntryOptions.InitCap);
            wordList.Add(word, FlagSet.Create('B'), MorphSet.Empty, WordEntryOptions.InitCap);

            var actual = wordList.Suggest(given, TestCancellation);

            actual.ShouldContain("word");
        }

        [Fact]
        public void suggest_doesnt_crash_on_empty_phonetics()
        {
            var affix = new AffixConfig.Builder()
            {
                Phone =
                {
                    new("AH(AEIOUY)-^", "*H")
                }
            }.Build();
            var wordListBuilder = new WordList.Builder(affix);
            wordListBuilder.Add("0th");
            var wordList = wordListBuilder.Build();

            var suggestions = wordList.Suggest("001", TestCancellation);

            suggestions.ShouldBeEmpty(customMessage: "number is truncated to zero-length string by the phonetics algorithm");
        }
    }
}
