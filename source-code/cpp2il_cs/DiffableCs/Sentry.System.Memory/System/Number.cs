namespace System;

internal static class Number
{
	private static class DoubleHelper
	{

		public static uint Exponent(double d) { }

		public static ulong Mantissa(double d) { }

	}

	private static readonly UInt64[] s_rgval64Power10; //Field offset: 0x0
	private static readonly SByte[] s_rgexp64Power10; //Field offset: 0x8
	private static readonly UInt64[] s_rgval64Power10By16; //Field offset: 0x10
	private static readonly Int16[] s_rgexp64Power10By16; //Field offset: 0x18

	private static Number() { }

	private static int abs(int value) { }

	public static void DecimalToNumber(decimal value, ref NumberBuffer number) { }

	private static uint DigitsToInt(ReadOnlySpan<Byte> digits, int count) { }

	private static ulong Mul32x32To64(uint a, uint b) { }

	private static ulong Mul64Lossy(ulong a, ulong b, ref int pexp) { }

	internal static bool NumberBufferToDouble(ref NumberBuffer number, out double value) { }

	private static double NumberToDouble(ref NumberBuffer number) { }

	public static void RoundNumber(ref NumberBuffer number, int pos) { }

}

