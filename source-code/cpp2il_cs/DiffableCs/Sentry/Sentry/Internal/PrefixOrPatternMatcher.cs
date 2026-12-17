namespace Sentry.Internal;

internal class PrefixOrPatternMatcher : IStringOrRegexMatcher
{
	[CompilerGenerated]
	private StringComparison <comparison>P; //Field offset: 0x10

	public PrefixOrPatternMatcher(StringComparison comparison = 5) { }

	[NullableContext(1)]
	public override bool IsMatch(StringOrRegex stringOrRegex, string value) { }

}

