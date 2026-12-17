namespace System.Net;

internal class DelegatedStream : Stream
{
	private readonly Stream _stream; //Field offset: 0x28
	private readonly NetworkStream _netStream; //Field offset: 0x30

	protected Stream BaseStream
	{
		 get { } //Length: 8
	}

	public virtual bool CanRead
	{
		 get { } //Length: 32
	}

	public virtual bool CanSeek
	{
		 get { } //Length: 32
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 32
	}

	public virtual long Length
	{
		 get { } //Length: 124
	}

	public virtual long Position
	{
		 get { } //Length: 128
		 set { } //Length: 148
	}

	protected DelegatedStream(Stream stream) { }

	public virtual IAsyncResult BeginRead(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public virtual IAsyncResult BeginWrite(Byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public virtual void Close() { }

	public virtual int EndRead(IAsyncResult asyncResult) { }

	public virtual void EndWrite(IAsyncResult asyncResult) { }

	public virtual void Flush() { }

	public virtual Task FlushAsync(CancellationToken cancellationToken) { }

	protected Stream get_BaseStream() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual Task<Int32> ReadAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	public virtual void Write(Byte[] buffer, int offset, int count) { }

	public virtual Task WriteAsync(Byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

}

