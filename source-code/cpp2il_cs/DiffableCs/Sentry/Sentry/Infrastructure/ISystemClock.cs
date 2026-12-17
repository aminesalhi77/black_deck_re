namespace Sentry.Infrastructure;

public interface ISystemClock
{

	public DateTimeOffset GetUtcNow() { }

}

