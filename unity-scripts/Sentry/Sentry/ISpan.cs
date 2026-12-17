using Sentry.Protocol;

namespace Sentry;

public interface ISpan : ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra
{
	new string? Description { get; set; }

	new string Operation { get; }

	new SpanStatus? Status { get; }

	ISpan StartChild(string operation);

	void Finish();

	void Finish(SpanStatus status);
}
