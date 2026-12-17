namespace Sentry.Unity;

[Extension]
internal static class TagValueNormalizer
{

	[Extension]
	[NullableContext(1)]
	internal static string ToTagValue(bool value) { }

}

