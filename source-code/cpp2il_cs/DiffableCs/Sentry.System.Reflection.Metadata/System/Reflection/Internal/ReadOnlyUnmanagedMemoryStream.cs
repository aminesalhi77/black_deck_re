namespace System.Reflection.Internal;

internal sealed class ReadOnlyUnmanagedMemoryStream : Stream
{
	private readonly Byte* _data; //Field offset: 0x28
	private readonly int _length; //Field offset: 0x30
	private int _position; //Field offset: 0x34

	public virtual bool CanRead
	{
		 get { } //Length: 8
	}

	public virtual bool CanSeek
	{
		 get { } //Length: 8
	}

	public virtual bool CanWrite
	{
		 get { } //Length: 8
	}

	public virtual long Length
	{
		 get { } //Length: 8
	}

	public virtual long Position
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public ReadOnlyUnmanagedMemoryStream(Byte* data, int length) { }

	public virtual void Flush() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	[NullableContext(1)]
	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual int ReadByte() { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	[NullableContext(1)]
	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

