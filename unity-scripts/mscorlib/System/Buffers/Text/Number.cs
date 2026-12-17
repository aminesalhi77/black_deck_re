namespace System.Buffers.Text;

internal static class Number
{
	private static readonly ulong[] s_rgval64Power10;

	private static readonly sbyte[] s_rgexp64Power10;

	private static readonly ulong[] s_rgval64Power10By16;

	private static readonly short[] s_rgexp64Power10By16;

	public static void DecimalToNumber(decimal value, ref NumberBuffer number)
	{
	}

	public static void RoundNumber(ref NumberBuffer number, int pos)
	{
	}
}
