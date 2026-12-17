namespace Nakama;

public class Retry
{
	private readonly int ExponentialBackoff;

	public int JitterBackoff { get; }

	internal Retry(int expoBackoff, int jitterBackoff)
	{
	}
}
