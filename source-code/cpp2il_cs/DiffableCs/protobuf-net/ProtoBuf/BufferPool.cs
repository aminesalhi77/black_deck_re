namespace ProtoBuf;

internal sealed class BufferPool
{
	private static readonly Object[] pool; //Field offset: 0x0

	private static BufferPool() { }

	internal static Byte[] GetBuffer() { }

	internal static void ReleaseBufferToPool(ref Byte[] buffer) { }

	internal static void ResizeAndFlushLeft(ref Byte[] buffer, int toFitAtLeastBytes, int copyFromIndex, int copyBytes) { }

}

