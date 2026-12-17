namespace System.Threading.Tasks.Sources;

internal static class ManualResetValueTaskSourceCoreShared
{
	internal static readonly Action<Object> s_sentinel; //Field offset: 0x0

	private static ManualResetValueTaskSourceCoreShared() { }

	private static void CompletionSentinel(object _) { }

	[StackTraceHidden]
	internal static void ThrowInvalidOperationException() { }

}

