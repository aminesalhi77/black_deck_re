namespace Sentry.Infrastructure;

public sealed class SystemClock : ISystemClock
{
	[Nullable(1)]
	public static readonly SystemClock Clock; //Field offset: 0x0

	private static SystemClock() { }

	private SystemClock() { }

	public override DateTimeOffset GetUtcNow() { }

}

