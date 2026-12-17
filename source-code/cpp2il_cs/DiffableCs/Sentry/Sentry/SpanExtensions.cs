namespace Sentry;

[EditorBrowsable(EditorBrowsableState::Never (1))]
[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class SpanExtensions
{

	[Extension]
	public static ITransactionTracer GetTransaction(ISpan span) { }

	[Extension]
	public static ISpan StartChild(ISpan span, string operation, string description) { }

}

