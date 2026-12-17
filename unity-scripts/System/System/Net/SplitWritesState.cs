namespace System.Net;

internal class SplitWritesState
{
	private const int c_SplitEncryptedBuffersSize = 65536;

	private BufferOffsetSize[] _UserBuffers;

	private int _Index;

	private int _LastBufferConsumed;

	private BufferOffsetSize[] _RealBuffers;

	internal bool IsDone => false;

	internal SplitWritesState(BufferOffsetSize[] buffers)
	{
	}

	internal BufferOffsetSize[] GetNextBuffers()
	{
		return null;
	}
}
