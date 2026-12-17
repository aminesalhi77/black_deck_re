using System.Runtime.CompilerServices;

namespace System.Buffers.Text;

internal static class Base64
{
	private static readonly sbyte[] s_decodingMap;

	private static readonly byte[] s_encodingMap;

	public static OperationStatus EncodeToUtf8(ReadOnlySpan<byte> bytes, Span<byte> utf8, out int bytesConsumed, out int bytesWritten, bool isFinalBlock = true)
	{
		bytesConsumed = default;
		bytesWritten = default;
		return OperationStatus.Done;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int GetMaxEncodedToUtf8Length(int length)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int Encode(ref byte threeBytes, ref byte encodingMap)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int EncodeAndPadOne(ref byte twoBytes, ref byte encodingMap)
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int EncodeAndPadTwo(ref byte oneByte, ref byte encodingMap)
	{
		return 0;
	}
}
