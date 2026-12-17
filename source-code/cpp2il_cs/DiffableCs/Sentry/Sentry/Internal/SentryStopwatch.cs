namespace Sentry.Internal;

internal struct SentryStopwatch
{
	private static readonly double StopwatchTicksPerTimeSpanTick; //Field offset: 0x0
	private static readonly double StopwatchTicksPerNs; //Field offset: 0x8
	private long _startTimestamp; //Field offset: 0x0
	private DateTimeOffset _startDateTimeOffset; //Field offset: 0x8

	public DateTimeOffset CurrentDateTimeOffset
	{
		 get { } //Length: 160
	}

	public TimeSpan Elapsed
	{
		 get { } //Length: 188
	}

	public DateTimeOffset StartDateTimeOffset
	{
		 get { } //Length: 12
	}

	private static SentryStopwatch() { }

	private long Diff() { }

	public DateTimeOffset get_CurrentDateTimeOffset() { }

	public TimeSpan get_Elapsed() { }

	public DateTimeOffset get_StartDateTimeOffset() { }

	public static SentryStopwatch StartNew() { }

}

