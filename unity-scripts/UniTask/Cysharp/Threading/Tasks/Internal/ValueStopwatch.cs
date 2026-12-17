namespace Cysharp.Threading.Tasks.Internal;

internal readonly struct ValueStopwatch
{
	private static readonly double TimestampToTicks;

	private readonly long startTimestamp = 0L;

	public bool IsInvalid => false;

	public long ElapsedTicks => 0L;

	public static ValueStopwatch StartNew()
	{
		return default;
	}

	private ValueStopwatch(long startTimestamp)
	{
	}
}
