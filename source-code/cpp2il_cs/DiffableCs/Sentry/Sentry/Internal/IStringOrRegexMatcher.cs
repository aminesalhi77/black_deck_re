namespace Sentry.Internal;

[NullableContext(1)]
internal interface IStringOrRegexMatcher
{

	public bool IsMatch(StringOrRegex stringOrRegex, string value) { }

}

