using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace WeCantSpell.Hunspell;

[DebuggerDisplay("Count = {Count}")]
public readonly struct PatternSet : IReadOnlyList<PatternEntry>
{
    public static PatternSet Empty { get; } = new([]);

    public static PatternSet Create(IEnumerable<PatternEntry> entries)
    {
#if HAS_THROWNULL
        ArgumentNullException.ThrowIfNull(entries);
#else
        ExceptionEx.ThrowIfArgumentNull(entries, nameof(entries));
#endif

        return new([.. entries]);
    }

    internal PatternSet(PatternEntry[] patterns)
    {
        _patterns = patterns;
    }

    private readonly PatternEntry[]? _patterns;

    public int Count => _patterns is not null ? _patterns.Length : 0;

    public bool IsEmpty => _patterns is not { Length: > 0 };

    public bool HasItems => _patterns is { Length: > 0 };

    public PatternEntry this[int index]
    {
        get
        {
#if HAS_THROWOOR
            ArgumentOutOfRangeException.ThrowIfLessThan(index, 0);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count);
#else
            ExceptionEx.ThrowIfArgumentLessThan(index, 0, nameof(index));
            ExceptionEx.ThrowIfArgumentGreaterThanOrEqual(index, Count, nameof(index));
#endif

            if (_patterns is null)
            {
                ExceptionEx.ThrowInvalidOperation("Not initialized");
            }

            return _patterns![index];
        }
    }

    public IEnumerator<PatternEntry> GetEnumerator() => ((IEnumerable<PatternEntry>)(_patterns ?? [])).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Forbid compoundings when there are special patterns at word bound.
    /// </summary>
    /// <param name="word">The compound word.</param>
    /// <param name="pos">The position of the join.</param>
    /// <param name="r1">The entry of the first word.</param>
    /// <param name="p1">The prefix that built the first word, if any.</param>
    /// <param name="s1">The suffix that built the first word, if any.</param>
    /// <param name="r2">The entry of the second word.</param>
    /// <param name="p2">The prefix that built the second word, if any.</param>
    /// <param name="s2">The suffix that built the second word, if any.</param>
    internal bool Check(ReadOnlySpan<char> word, int pos, WordEntry r1, PrefixEntry? p1, SuffixEntry? s1, WordEntry r2, PrefixEntry? p2, SuffixEntry? s2)
    {
        if (_patterns is { Length: > 0 })
        {
            var wordAfterPos = word.Slice(pos);

            foreach (var patternEntry in _patterns)
            {
                if (
                    (
                        patternEntry.Condition.IsZero
                        ||
                        JoinSideHasFlag(r1, patternEntry.Condition, p1, s1)
                    )
                    &&
                    (
                        patternEntry.Condition2.IsZero
                        ||
                        JoinSideHasFlag(r2, patternEntry.Condition2, p2, s2)
                    )
                    &&
                    // zero length pattern => only TESTAFF
                    // zero pattern (0/flag) => unmodified stem (zero affixes allowed)
                    (
                        string.IsNullOrEmpty(patternEntry.Pattern)
                        ||
                        PatternWordCheck(word, pos, patternEntry.Pattern.StartsWith('0') ? r1.Word : patternEntry.Pattern)
                    )
                    &&
                    StringEx.IsSubset(patternEntry.Pattern2, wordAfterPos)
                )
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// One side of a compound join carries a flag when the dictionary entry has it, or when a prefix or
    /// suffix that built that side passes it on through its continuation classes.
    /// </summary>
    internal static bool JoinSideHasFlag(WordEntry entry, FlagValue condition, PrefixEntry? prefix, SuffixEntry? suffix) =>
        entry.ContainsFlag(condition)
        ||
        (prefix is not null && prefix.ContainsContClass(condition))
        ||
        (suffix is not null && suffix.ContainsContClass(condition));

    private static bool PatternWordCheck(ReadOnlySpan<char> word, int pos, string other) =>
        other.Length <= pos
        && word.Slice(pos - other.Length).StartsWith(other.AsSpan());
}
