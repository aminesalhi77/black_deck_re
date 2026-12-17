namespace Sentry;

public interface ISpanData : ITraceContext, IHasData, IHasTags, IHasExtra
{

	public Nullable<DateTimeOffset> EndTimestamp
	{
		 get { } //Length: 0
	}

	public bool IsFinished
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public IReadOnlyDictionary<String, Measurement> Measurements
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public DateTimeOffset StartTimestamp
	{
		 get { } //Length: 0
	}

	public Nullable<DateTimeOffset> get_EndTimestamp() { }

	public bool get_IsFinished() { }

	[NullableContext(1)]
	public IReadOnlyDictionary<String, Measurement> get_Measurements() { }

	public DateTimeOffset get_StartTimestamp() { }

}

