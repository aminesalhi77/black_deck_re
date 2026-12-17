using System.ComponentModel;

namespace Sentry;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class SpanExtensions
{
	public static ISpan StartChild(this ISpan span, string operation, string? description)
	{
		return null;
	}

	public static ITransactionTracer GetTransaction(this ISpan span)
	{
		return null;
	}
}
