namespace System.Reflection.Internal;

internal static class ImmutableByteArrayInterop
{
	private struct ByteArrayUnion
	{
		internal Byte[] UnderlyingArray; //Field offset: 0x0
		internal ImmutableArray<Byte> ImmutableArray; //Field offset: 0x0

	}


	internal static ImmutableArray<Byte> DangerousCreateFromUnderlyingArray(ref Byte[] array) { }

}

