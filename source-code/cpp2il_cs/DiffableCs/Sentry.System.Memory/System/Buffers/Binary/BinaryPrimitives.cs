namespace System.Buffers.Binary;

internal static class BinaryPrimitives
{

	[CLSCompliant(False)]
	public static uint ReadUInt32LittleEndian(ReadOnlySpan<Byte> source) { }

	[CLSCompliant(False)]
	public static uint ReverseEndianness(uint value) { }

	[CLSCompliant(False)]
	public static ulong ReverseEndianness(ulong value) { }

	[CLSCompliant(False)]
	public static bool TryWriteUInt32BigEndian(Span<Byte> destination, uint value) { }

	[CLSCompliant(False)]
	public static void WriteUInt32BigEndian(Span<Byte> destination, uint value) { }

}

