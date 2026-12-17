namespace Sentry.Protocol;

[NullableContext(2)]
public interface ITraceContext
{

	public string Description
	{
		 get { } //Length: 0
	}

	public Nullable<Boolean> IsSampled
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public string Operation
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public Nullable<SpanId> ParentSpanId
	{
		 get { } //Length: 0
	}

	public SpanId SpanId
	{
		 get { } //Length: 0
	}

	public Nullable<SpanStatus> Status
	{
		 get { } //Length: 0
	}

	public SentryId TraceId
	{
		 get { } //Length: 0
	}

	public string get_Description() { }

	public Nullable<Boolean> get_IsSampled() { }

	[NullableContext(1)]
	public string get_Operation() { }

	public Nullable<SpanId> get_ParentSpanId() { }

	public SpanId get_SpanId() { }

	public Nullable<SpanStatus> get_Status() { }

	public SentryId get_TraceId() { }

}

