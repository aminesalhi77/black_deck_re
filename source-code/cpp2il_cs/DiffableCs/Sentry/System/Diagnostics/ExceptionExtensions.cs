namespace System.Diagnostics;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class ExceptionExtensions
{
	[Nullable(2)]
	private static readonly FieldInfo stackTraceString; //Field offset: 0x0

	private static ExceptionExtensions() { }

	[Extension]
	public static T Demystify(T exception) { }

	[Extension]
	private static void SetStackTracesString(Exception exception, string value) { }

}

