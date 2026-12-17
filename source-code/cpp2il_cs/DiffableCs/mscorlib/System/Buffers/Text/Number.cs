namespace System.Buffers.Text;

internal static class Number
{
	private static readonly UInt64[] s_rgval64Power10; //Field offset: 0x0
	private static readonly SByte[] s_rgexp64Power10; //Field offset: 0x8
	private static readonly UInt64[] s_rgval64Power10By16; //Field offset: 0x10
	private static readonly Int16[] s_rgexp64Power10By16; //Field offset: 0x18

	private static Number() { }

	public static void DecimalToNumber(decimal value, ref NumberBuffer number) { }

	public static void RoundNumber(ref NumberBuffer number, int pos) { }

}

