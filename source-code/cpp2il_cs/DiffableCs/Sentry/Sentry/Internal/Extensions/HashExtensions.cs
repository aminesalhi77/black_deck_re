namespace Sentry.Internal.Extensions;

[Extension]
internal static class HashExtensions
{

	[Extension]
	[NullableContext(1)]
	public static string GetHashString(string str, bool upperCase = true) { }

}

