namespace Sentry.Internal.Extensions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class StringExtensions
{

	[Extension]
	[NullableContext(2)]
	public static string NullIfWhitespace(string str) { }

	[Extension]
	public static string ToSnakeCase(string str) { }

}

