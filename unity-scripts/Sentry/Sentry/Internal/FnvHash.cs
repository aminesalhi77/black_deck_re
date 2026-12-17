namespace Sentry.Internal;

internal struct FnvHash
{
	private int HashCode { get; set; } = 0;

	public FnvHash()
	{
	}

	private void Combine(byte data)
	{
	}

	private static int ComputeHash(byte[] data)
	{
		return 0;
	}

	public static int ComputeHash(string data)
	{
		return 0;
	}
}
