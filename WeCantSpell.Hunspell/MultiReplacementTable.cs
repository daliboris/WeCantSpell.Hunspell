using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace WeCantSpell.Hunspell;

[DebuggerDisplay("Count = {Count}")]
public sealed class MultiReplacementTable : IReadOnlyDictionary<string, MultiReplacementEntry>
{
    public static readonly MultiReplacementTable Empty = TakeDictionary([]);

    public static MultiReplacementTable Create(Dictionary<string, MultiReplacementEntry>? replacements) =>
        replacements is null
            ? Empty
            : TakeDictionary(TextDictionary<MultiReplacementEntry>.MapFromDictionary(replacements));

    internal static MultiReplacementTable Create(TextDictionary<MultiReplacementEntry>? replacements) =>
        replacements is null
            ? Empty
            : TakeDictionary(TextDictionary<MultiReplacementEntry>.Clone(replacements));

    internal static MultiReplacementTable TakeDictionary(TextDictionary<MultiReplacementEntry>? replacements) =>
        replacements is null ? Empty : new MultiReplacementTable(replacements);

    private MultiReplacementTable(TextDictionary<MultiReplacementEntry> replacements)
    {
        _replacements = replacements;
    }

    private readonly TextDictionary<MultiReplacementEntry> _replacements;

    public MultiReplacementEntry this[string key] => _replacements[key];

    public int Count => _replacements.Count;

    public bool HasReplacements => _replacements.HasItems;

    public IEnumerable<string> Keys => _replacements.Keys;

    public IEnumerable<MultiReplacementEntry> Values => _replacements.Values;

    public IEnumerator<KeyValuePair<string, MultiReplacementEntry>> GetEnumerator() => _replacements.AsEnumerable().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public bool ContainsKey(string key) => _replacements.ContainsKey(key);

    public bool TryGetValue(
        string key,
#if !NO_EXPOSED_NULLANNOTATIONS
        [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)]
#endif
        out MultiReplacementEntry value
    ) => _replacements.TryGetValue(key, out value);

    internal bool TryConvert(string text, out string converted)
    {
        if (text.Length > 0 && HasReplacements)
        {
            var appliedConversion = false;
            var convertedBuilder = new StringBuilderSpan(text.Length);

            for (var i = 0; i < text.Length; i++)
            {
                if (TryFindLargestApplicableConversion(text.AsSpan(i), i == 0, out var patternLength, out var replacementText))
                {
                    convertedBuilder.Append(replacementText);
                    i += patternLength - 1;
                    appliedConversion = true;
                }
                else
                {
                    convertedBuilder.Append(text[i]);
                }
            }

            if (appliedConversion)
            {
                converted = convertedBuilder.GetStringAndDispose();
                return true;
            }
            else
            {
                convertedBuilder.Dispose();
            }
        }

        converted = string.Empty;
        return false;
    }

    internal bool TryConvert(ReadOnlySpan<char> text, out string converted)
    {
        if (text.Length > 0 && HasReplacements)
        {
            var appliedConversion = false;
            var convertedBuilder = new StringBuilderSpan(text.Length);

            for (var i = 0; i < text.Length; i++)
            {
                if (TryFindLargestApplicableConversion(text.Slice(i), i == 0, out var patternLength, out var replacementText))
                {
                    convertedBuilder.Append(replacementText);

                    i += patternLength - 1;
                    appliedConversion = true;
                }
                else
                {
                    convertedBuilder.Append(text[i]);
                }
            }

            if (appliedConversion)
            {
                converted = convertedBuilder.GetStringAndDispose();
                return true;
            }
            else
            {
                convertedBuilder.Dispose();
            }
        }

        converted = string.Empty;
        return false;
    }

    internal void ConvertAll(List<string> slst)
    {
        if (HasReplacements)
        {
            for (var j = 0; j < slst.Count; j++)
            {
                if (TryConvert(slst[j], out var wspace))
                {
                    slst[j] = wspace;
                }
            }
        }
    }

    /// <summary>
    /// Finds the longest conversion matching the given <paramref name="text"/> from the left that has a replacement to apply.
    /// </summary>
    /// <remarks>
    /// The longest match may have nothing to apply, for example an end-anchored pattern that is not at the end of the word,
    /// so shorter patterns are tried too.
    /// </remarks>
    private bool TryFindLargestApplicableConversion(ReadOnlySpan<char> text, bool atStart, out int patternLength, out string replacementText)
    {
        for (patternLength = text.Length; patternLength > 0; patternLength--)
        {
            if (
                _replacements.TryGetValue(text.Slice(0, patternLength), out var entry)
                && entry.ExtractReplacementText(text.Length, atStart) is { Length: > 0 } value)
            {
                replacementText = value;
                return true;
            }
        }

        replacementText = string.Empty;
        return false;
    }
}
