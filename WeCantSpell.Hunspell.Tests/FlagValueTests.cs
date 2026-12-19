using Shouldly;

using Xunit;

namespace WeCantSpell.Hunspell.Tests;

public class FlagValueTests
{
    [Theory]
    [InlineData('*', true)]
    [InlineData('?', true)]
    [InlineData('A', false)]
    public void recognizes_compound_rule_wildcards(char value, bool expected)
    {
        var flag = new FlagValue(value);

        flag.IsWildcard.ShouldBe(expected);
        flag.IsNotWildcard.ShouldBe(!expected);
    }
}
