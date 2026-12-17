namespace Ionic.Zlib;

[Nullable(0)]
[NullableContext(1)]
public class DeflateStream : Stream
{
	internal ZlibBaseStream _baseStream; //Field offset: 0x28
	internal Stream _innerStream; //Field offset: 0x30
	private bool _disposed; //Field offset: 0x38

	public virtual bool CanRead
	{
		 get { } //Length: 120
	}

	public virtual bool CanSeek
	{
		 get { } //Length: 8
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 120
	}

	public virtual long Length
	{
		 get { } //Length: 56
	}

	public virtual long Position
	{
		 get { } //Length: 80
		 set { } //Length: 56
	}

	public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level) { }

	public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen) { }

	protected virtual void Dispose(bool disposing) { }

	public virtual void Flush() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

