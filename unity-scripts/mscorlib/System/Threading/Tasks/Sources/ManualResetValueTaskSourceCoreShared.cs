using System.Diagnostics;

namespace System.Threading.Tasks.Sources;

internal static class ManualResetValueTaskSourceCoreShared
{
	internal static readonly Action<object> s_sentinel;

	[StackTraceHidden]
	internal static void ThrowInvalidOperationException()
	{
	}

	private static void CompletionSentinel(object _)
	{
	}
}
