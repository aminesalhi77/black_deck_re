namespace System.Net;

internal class ScatterGatherBuffers
{
	private class MemoryChunk
	{
		internal byte[] Buffer;

		internal int FreeOffset;

		internal MemoryChunk Next;

		internal MemoryChunk(int bufferSize)
		{
		}
	}

	private MemoryChunk headChunk;

	private MemoryChunk currentChunk;

	private int nextChunkLength;

	private int totalLength;

	private int chunkCount;

	private bool Empty => false;

	internal int Length => 0;

	internal ScatterGatherBuffers()
	{
	}

	internal ScatterGatherBuffers(long totalSize)
	{
	}

	internal BufferOffsetSize[] GetBuffers()
	{
		return null;
	}

	internal void Write(byte[] buffer, int offset, int count)
	{
	}

	private MemoryChunk AllocateMemoryChunk(int newSize)
	{
		return null;
	}
}
