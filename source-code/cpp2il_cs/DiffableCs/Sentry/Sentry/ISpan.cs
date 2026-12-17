namespace Sentry;

[NullableContext(1)]
public interface ISpan : ISpanData, ITraceContext, IHasData, IHasTags, IHasExtra
{

	[Nullable(2)]
	public string Description
	{
		[NullableContext(2)]
		 get { } //Length: 0
		[NullableContext(2)]
		 set { } //Length: 0
	}

	public string Operation
	{
		 get { } //Length: 0
	}

	public Nullable<SpanStatus> Status
	{
		 get { } //Length: 0
	}

	public void Finish() { }

	public void Finish(SpanStatus status) { }

	[NullableContext(2)]
	public string get_Description() { }

	public string get_Operation() { }

	public Nullable<SpanStatus> get_Status() { }

	[NullableContext(2)]
	public void set_Description(string value) { }

	public ISpan StartChild(string operation) { }

}

