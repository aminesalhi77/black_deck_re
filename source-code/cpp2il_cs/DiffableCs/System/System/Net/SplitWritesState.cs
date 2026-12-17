namespace System.Net;

internal class SplitWritesState
{
	private const int c_SplitEncryptedBuffersSize = 65536; //Field offset: 0x0
	private BufferOffsetSize[] _UserBuffers; //Field offset: 0x10
	private int _Index; //Field offset: 0x18
	private int _LastBufferConsumed; //Field offset: 0x1C
	private BufferOffsetSize[] _RealBuffers; //Field offset: 0x20

	internal bool IsDone
	{
		internal get { } //Length: 108
	}

	internal SplitWritesState(BufferOffsetSize[] buffers) { }

	internal bool get_IsDone() { }

	internal BufferOffsetSize[] GetNextBuffers() { }

}

