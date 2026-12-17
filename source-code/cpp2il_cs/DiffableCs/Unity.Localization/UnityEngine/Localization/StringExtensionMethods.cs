namespace UnityEngine.Localization;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class StringExtensionMethods
{
	private static readonly Regex s_WhitespaceRegex; //Field offset: 0x0

	private static StringExtensionMethods() { }

	[Extension]
	public static string ReplaceWhiteSpaces(string str, string replacement = "") { }

}

