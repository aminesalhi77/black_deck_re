namespace System;

internal static class Number
{
	private static class DoubleHelper
	{
		public static uint Exponent(double d)
		{
			return 0u;
		}

		public static ulong Mantissa(double d)
		{
			return 0uL;
		}
	}

	private static readonly ulong[] s_rgval64Power10;

	private static readonly sbyte[] s_rgexp64Power10;

	private static readonly ulong[] s_rgval64Power10By16;

	private static readonly short[] s_rgexp64Power10By16;

	public static void RoundNumber(ref NumberBuffer number, int pos)
	{
	}

	internal static bool NumberBufferToDouble(ref NumberBuffer number, out double value)
	{
		value = default;
		return false;
	}

	public static void DecimalToNumber(decimal value, ref NumberBuffer number)
	{
	}

	private static uint DigitsToInt(ReadOnlySpan<byte> digits, int count)
	{
		return 0u;
	}

	private static ulong Mul32x32To64(uint a, uint b)
	{
		return 0uL;
	}

	private static ulong Mul64Lossy(ulong a, ulong b, ref int pexp)
	{
		return 0uL;
	}

	private static int abs(int value)
	{
		return 0;
	}

	private static double NumberToDouble(ref NumberBuffer number)
	{
		return 0.0;
	}
}
