namespace CodeStage.AntiCheat.Utils;

[Nullable(0)]
[NullableContext(1)]
internal class ThreadSafeRandom
{
	[ThreadStatic]
	private static Random local; //Field offset: 0x80000000
	private static readonly Random Global; //Field offset: 0x0

	private static ThreadSafeRandom() { }

	public ThreadSafeRandom() { }

	public static int Next(int minInclusive, int maxExclusive) { }

	public static int Next() { }

	public static int Next(int maxExclusive) { }

	public static void NextBytes(Byte[] buffer) { }

	public static void NextChars(Char[] buffer) { }

	private static void NextChars(Random random, Char[] buffer) { }

	public static long NextLong(long minInclusive, long maxExclusive) { }

	private static long NextLong(Random random, long minInclusive, long maxExclusive) { }

}

