namespace System.Reflection.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class StreamMemoryBlockProvider : MemoryBlockProvider
{
	private Stream _stream; //Field offset: 0x10
	private readonly object _streamGuard; //Field offset: 0x18
	private readonly bool _leaveOpen; //Field offset: 0x20
	private bool _useMemoryMap; //Field offset: 0x21
	private readonly bool _isFileStream; //Field offset: 0x22
	private readonly long _imageStart; //Field offset: 0x28
	private readonly int _imageSize; //Field offset: 0x30
	private IDisposable _lazyMemoryMap; //Field offset: 0x38

	public virtual int Size
	{
		 get { } //Length: 8
	}

	public StreamMemoryBlockProvider(Stream stream, long imageStart, int imageSize, bool isFileStream, bool leaveOpen) { }

	protected virtual void Dispose(bool disposing) { }

	public virtual int get_Size() { }

	protected virtual AbstractMemoryBlock GetMemoryBlockImpl(int start, int size) { }

	public virtual Stream GetStream(out StreamConstraints constraints) { }

	internal static NativeHeapMemoryBlock ReadMemoryBlockNoLock(Stream stream, bool isFileStream, long start, int size) { }

	private bool TryCreateMemoryMappedFileBlock(long start, int size, out MemoryMappedFileBlock block) { }

}

