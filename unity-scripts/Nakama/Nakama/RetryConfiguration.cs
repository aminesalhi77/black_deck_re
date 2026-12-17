namespace Nakama;

public class RetryConfiguration
{
	public int BaseDelayMs { get; }

	public Jitter Jitter { get; }

	public int MaxAttempts { get; }

	public RetryListener RetryListener { get; }

	public RetryConfiguration(int baseDelayMs, int maxRetries, RetryListener listener, Jitter jitter)
	{
	}
}
