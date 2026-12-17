namespace System.Diagnostics;

internal sealed class RandomNumberGenerator
{
	[ThreadStatic]
	private static RandomNumberGenerator t_random; //Field offset: 0x80000000
	private ulong _s0; //Field offset: 0x10
	private ulong _s1; //Field offset: 0x18
	private ulong _s2; //Field offset: 0x20
	private ulong _s3; //Field offset: 0x28

	public static RandomNumberGenerator Current
	{
		 get { } //Length: 132
	}

	public RandomNumberGenerator() { }

	public static RandomNumberGenerator get_Current() { }

	public long Next() { }

	private ulong Rol64(ulong x, int k) { }

}

