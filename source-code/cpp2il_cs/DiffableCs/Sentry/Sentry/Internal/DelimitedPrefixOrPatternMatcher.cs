namespace Sentry.Internal;

internal class DelimitedPrefixOrPatternMatcher : IStringOrRegexMatcher
{
	[CompilerGenerated]
	private char <delimiter>P; //Field offset: 0x10
	[CompilerGenerated]
	private StringComparison <comparison>P; //Field offset: 0x14

	public DelimitedPrefixOrPatternMatcher(char delimiter = ., StringComparison comparison = 5) { }

	[NullableContext(1)]
	public override bool IsMatch(StringOrRegex stringOrRegex, string value) { }

}

