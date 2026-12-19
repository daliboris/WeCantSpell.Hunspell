# WeCantSpell.Hunspell Changelog

All notable changes to this project will be documented in this file.

## Unreleased

- Suggestions rejected by the dictionary are removed for words with mixed case too ([hunspell #712](https://github.com/hunspell/hunspell/issues/712))
- Each part of a suggestion containing a space is checked ([hunspell #175](https://github.com/hunspell/hunspell/issues/175))
- A word is not suggested as its own correction by `MAP` or by a swap of non-adjacent letters ([hunspell #1058](https://github.com/hunspell/hunspell/issues/1058))
- `FlagValue.IsNotWildcard` is false for `?` too, and all the special characters of a `PHONE` rule end its literal part
- Port is synced to hunspell `deb97e0` (2026-12-18), the changes below come from there
- Checking
  - Numbers written in Arabic-Indic and Persian digits are accepted ([hunspell #353](https://github.com/hunspell/hunspell/issues/353))
  - A capitalized word with another inner capital is accepted at the start of a sentence, such as `ULinda` for `uLinda` ([hunspell #106](https://github.com/hunspell/hunspell/issues/106))
  - `FORCEUCASE` accepts a compound word with any original capital, not only with a capitalized first letter
  - A `CIRCUMFIX` prefix is refused without its suffix ([hunspell #1060](https://github.com/hunspell/hunspell/issues/1060))
  - A valid affixed form is found behind a stem that is only for upper case words ([hunspell #1045](https://github.com/hunspell/hunspell/issues/1045))
  - `ICONV` and `OCONV` try a shorter pattern when the longest one has nothing to apply ([hunspell #1126](https://github.com/hunspell/hunspell/issues/1126))
  - `CHECKCOMPOUNDPATTERN` flags are found on the affixes of compound parts too ([hunspell #1143](https://github.com/hunspell/hunspell/issues/1143))
  - The replacements of `CHECKCOMPOUNDPATTERN` no longer damage the following splits of a compound word
  - `SIMPLIFIEDTRIPLE` applies to a short last part of a compound word too ([hunspell #151](https://github.com/hunspell/hunspell/issues/151))
- Suggestions
  - A suggestion converted by `OCONV` or capitalized back to the given word is removed or kept in its correct case ([hunspell #1002](https://github.com/hunspell/hunspell/issues/1002)), [tdf#125600](https://bugs.documentfoundation.org/show_bug.cgi?id=125600)
  - `TimeLimitCompoundSuggest` limits all the iterations together, so slow dictionaries get suggestions sooner but there may be fewer of them
- Limits
  - Adds `QueryOptions.TimeLimitCheckGlobal` to limit the checking of words that are split at break points
  - `MaxWordLen` applies to words after `ICONV` too
  - The size stated in a `.dic` file no longer allocates too much memory ([hunspell #1116](https://github.com/hunspell/hunspell/issues/1116))
- `WordList.Add` and `WordList.Remove`
  - `ICONV` is applied to the word ([hunspell #616](https://github.com/hunspell/hunspell/issues/616))
  - The upper case form of a word with inner capitals is added and removed with it ([hunspell #1174](https://github.com/hunspell/hunspell/issues/1174))

## 7.0.1 - 2025-11

- Fix for suggest capitalization after early exit

## 7.0.0 - 2025-11

- Adds dotnet 10 target
- Removes dotnet 6 target

## 6.0.4 - 2025-11

- Fix for suggest capitalization after early exit

## 6.0.3 - 2025-09

- Improves overall performance a tiny bit

## 6.0.2 - 2025-09

- Fixes default timeout for suggest steps [PR #110](https://github.com/aarondandy/WeCantSpell.Hunspell/pull/110)

## 6.0.1 - 2025-08

- Fix for numeric phonetic suggestions by [filipnavara](https://github.com/filipnavara) in [PR #104](https://github.com/aarondandy/WeCantSpell.Hunspell/pull/104)
- Fix for comments on MAP by [tbambuch](https://github.com/tbambuch) in [PR #105](https://github.com/aarondandy/WeCantSpell.Hunspell/pull/105)

## 6.0.0 - 2025-03

- Add and remove words from in-memory `WordList` instances, resolving [Issue #41](https://github.com/aarondandy/WeCantSpell.Hunspell/issues/41).
- (breaking) Add word methods respect `IgnoredChars` and `ComplexPrefixes` options now.
- (breaking) The netstandard2.0 assembly depends on System.Runtime.CompilerServices.Unsafe instead of System.Collections.Immutable like in previous versions.
- (breaking) Too many little API changes to mention them all 🤷.
- (breaking) Some "Immutable" method names are now "Extract" or "Build". I recommend using "Extract" for better performance.
- File loading is a bit faster now.

## 5.2.3 - 2025-09

- Fixes default timeout for suggest steps [PR #109](https://github.com/aarondandy/WeCantSpell.Hunspell/pull/109)

## 5.2.2 - 2025-02

- It's all just a little bit faster

## 5.2.1 - 2024-11

- Fixes affix alias parsing bug with comments [PR #99](https://github.com/aarondandy/WeCantSpell.Hunspell/pull/99)

## 5.2.0 - 2024-11

- Assorted performance improvements
- Lots of code cleanup

## 5.1.0 - 2024-10

- (breaking-ish) Fixes UWP issue with structs [PR #95](https://github.com/aarondandy/WeCantSpell.Hunspell/pull/95)

## 5.0.1 - 2024-10

- Fixes timing bug [PR #93](https://github.com/aarondandy/WeCantSpell.Hunspell/pull/93)
- Fixes suggest suffix bug [PR #94](https://github.com/aarondandy/WeCantSpell.Hunspell/pull/94)

## 5.0.0 - 2023-12

- Removes usages of `Environment.TickCount`: [PR #83](https://github.com/aarondandy/WeCantSpell.Hunspell/pull/83)
- Adds `net8.0` as a new target
- (breaking) Improves many collection types
- (breaking) Adds more exceptions for exceptional situations
- (breaking) Moves ArrayBuilder to internal
- Updates to match unreleased changes and fixes from Hunspell
- Assorted performance related changes
- Restricts unsafe code to netstandard2.0 builds

## 4.1.0 - 2023-11

- Updates the library to match changes in [Hunspell 1.7.2](https://github.com/hunspell/hunspell/releases/tag/v1.7.2)

## 4.0.0 - 2022-05

- Changes library target to net6.0 and netstandard2.0
- [Fixes suggest affix performance problems](https://github.com/aarondandy/WeCantSpell.Hunspell/issues/40)
- Adds `ReadOnlySpan<char>` overloads for Check and Suggest.
- General improvements to check and suggest performance
- CancellationToken support added to Check and Suggest calls
- Allows customization of timeouts and other options for Check and Suggest calls

## 3.1.2 - 2022-03-23

- [Fixes an index out of range bug](https://github.com/aarondandy/WeCantSpell.Hunspell/issues/71)

## 3.1.1 - 2022-02-21

- [Fixes a character classification bug](https://github.com/aarondandy/WeCantSpell.Hunspell/pull/54)
- Code simplification

## 3.1.0 - 2022-02-21

- Adds a target for net461
- Applies new changes and fixes to match origin
- Project and build has been modernized for newer .NET versions.

## 3.0.1 - 2018-09-05

- Adds a target for netstandard2.0
- References System.Memory
- Removes the net35 target
- A bunch of performance improvements
- Uses System.Memory instead of older custom solution

## 2.1.0 - 2018-08-22

- Allowed more usage of comments in ICONV and OCONV
- Performs BREAK check on 2nd word break
- Now uses SubStandard affix flag
- Adds phonetic entries to the replacement list
- Restricts compound replacement to using "middle" entries
- General suggesion improvements
- Reduce number of strange ngram suggestions
- Prefer suggestions for word pairs listed in dictionary
- Reduce compound word overgeneration

## 2.0.1 - 2018-07-22

- Applied upstream fixes for dotted `I` and Turkish
- Applied upstream fixes for forbidden words
- Applied upstream changes for Hungarian

## 2.0.0 - 2017-06-30

- Replaced .NET Framework 4.6.1 and 4.5.1 with a single 4.5 build (net45).
- Reduced nuget package size.
- Improved performance.
- Removed build for PCL Profile 259 (portable-net45+win8+wpa81+wp8).
- Removed build for .NET Standard 1.1 (netstandard1.1).
- Removed or made inaccessible members and types, including `WordEntrySet` and `WordEntry`.

## 1.1.0 - 2017-06-19

- New `WordEntryDetail` type to simplify storage.
- Reduced memory usage.
- Improved performance.
- Included fixes from source up to commit 77492a4.
- Project beautification 🐝.
- Able to read affix files with a flag mode of NUMBER.

## 1.0.0 - 2017-05-30

- Initial release of the project

The format is based on [Keep a Changelog](http://keepachangelog.com/) and this project tries its best to adhere to [Semantic Versioning](http://semver.org/).
