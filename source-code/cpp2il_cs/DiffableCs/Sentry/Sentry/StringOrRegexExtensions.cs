namespace Sentry;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class StringOrRegexExtensions
{

	[Extension]
	public static bool MatchesAny(string parameter, IEnumerable<StringOrRegex> patterns, IStringOrRegexMatcher matcher) { }

	[Extension]
	public static bool MatchesSubstringOrRegex(IEnumerable<StringOrRegex> patterns, string parameter) { }

}

