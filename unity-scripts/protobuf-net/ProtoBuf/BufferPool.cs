namespace ProtoBuf;

internal sealed class BufferPool
{
	private static readonly object[] pool;

	internal static byte[] GetBuffer()
	{
		return null;
	}

	internal static void ResizeAndFlushLeft(ref byte[] buffer, int toFitAtLeastBytes, int copyFromIndex, int copyBytes)
	{
	}

	internal static void ReleaseBufferToPool(ref byte[] buffer)
	{
	}
}
