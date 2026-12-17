namespace System.Collections.Immutable;

[Nullable(0)]
[NullableContext(2)]
internal static class Requires
{

	[DebuggerStepThrough]
	public static void Argument(bool condition) { }

	[DebuggerStepThrough]
	private static void FailArgumentNullException(string parameterName) { }

	[DebuggerStepThrough]
	[NullableContext(1)]
	public static void FailObjectDisposed(TDisposed disposed) { }

	[DebuggerStepThrough]
	public static void FailRange(string parameterName, string message = null) { }

	[DebuggerStepThrough]
	[NullableContext(1)]
	public static void NotNull(T value, string parameterName) { }

	[DebuggerStepThrough]
	public static void NotNullAllowStructs(T value, string parameterName) { }

	[DebuggerStepThrough]
	public static void Range(bool condition, string parameterName, string message = null) { }

}

