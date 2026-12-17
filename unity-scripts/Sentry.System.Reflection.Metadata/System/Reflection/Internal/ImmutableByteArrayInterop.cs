using System.Collections.Immutable;
using System.Runtime.InteropServices;

namespace System.Reflection.Internal;

internal static class ImmutableByteArrayInterop
{
	[StructLayout((LayoutKind)2)]
	private struct ByteArrayUnion
	{
		[FieldOffset(0)]
		internal byte[] UnderlyingArray;

		[FieldOffset(0)]
		internal ImmutableArray<byte> ImmutableArray;
	}

	internal static ImmutableArray<byte> DangerousCreateFromUnderlyingArray(ref byte[]? array)
	{
		return default;
	}
}
