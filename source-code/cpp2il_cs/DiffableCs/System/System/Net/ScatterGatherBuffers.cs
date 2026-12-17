namespace System.Net;

internal class ScatterGatherBuffers
{
	private class MemoryChunk
	{
		internal Byte[] Buffer; //Field offset: 0x10
		internal int FreeOffset; //Field offset: 0x18
		internal MemoryChunk Next; //Field offset: 0x20

		internal MemoryChunk(int bufferSize) { }

	}

	private MemoryChunk headChunk; //Field offset: 0x10
	private MemoryChunk currentChunk; //Field offset: 0x18
	private int nextChunkLength; //Field offset: 0x20
	private int totalLength; //Field offset: 0x24
	private int chunkCount; //Field offset: 0x28

	private bool Empty
	{
		private get { } //Length: 32
	}

	internal int Length
	{
		internal get { } //Length: 8
	}

	internal ScatterGatherBuffers() { }

	internal ScatterGatherBuffers(long totalSize) { }

	private MemoryChunk AllocateMemoryChunk(int newSize) { }

	private bool get_Empty() { }

	internal int get_Length() { }

	internal BufferOffsetSize[] GetBuffers() { }

	internal void Write(Byte[] buffer, int offset, int count) { }

}

