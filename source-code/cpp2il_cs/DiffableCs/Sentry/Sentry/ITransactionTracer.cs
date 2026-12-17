namespace Sentry;

public interface ITransactionTracer : ITransactionData, ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra, ITransactionContext, IEventLike, ISpan
{

	[Nullable(1)]
	public string Name
	{
		[NullableContext(1)]
		 get { } //Length: 0
		[NullableContext(1)]
		 set { } //Length: 0
	}

	[Nullable(1)]
	public IReadOnlyCollection<ISpan> Spans
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	public string get_Name() { }

	[NullableContext(1)]
	public IReadOnlyCollection<ISpan> get_Spans() { }

	[NullableContext(2)]
	public ISpan GetLastActiveSpan() { }

	[NullableContext(1)]
	public void set_Name(string value) { }

}

