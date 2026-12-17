namespace Crosstales.Common.Util;

[Nullable(0)]
[NullableContext(1)]
public class MemoryCacheStream : Stream
{
	private Byte[] cache; //Field offset: 0x28
	private long writePosition; //Field offset: 0x30
	private long readPosition; //Field offset: 0x38
	private long length; //Field offset: 0x40
	private int size; //Field offset: 0x48
	private readonly int maxSize; //Field offset: 0x4C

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
		 set { } //Length: 120
	}

	public MemoryCacheStream(int cacheSize = 65536, int maxCacheSize = 67108864) { }

	private void createCache() { }

	public virtual void Flush() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	private int read(Byte[] buff, int offset, int count) { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	private void write(Byte[] buff, int offset, int count) { }

	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

