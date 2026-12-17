namespace System.Diagnostics;

internal sealed class RandomNumberGenerator
{
	[ThreadStatic]
	private static RandomNumberGenerator t_random;

	private ulong _s0;

	private ulong _s1;

	private ulong _s2;

	private ulong _s3;

	public static RandomNumberGenerator Current => null;

	private ulong Rol64(ulong x, int k)
	{
		return 0uL;
	}

	public long Next()
	{
		return 0L;
	}
}
