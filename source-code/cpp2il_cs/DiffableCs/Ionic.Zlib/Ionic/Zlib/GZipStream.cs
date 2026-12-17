namespace Ionic.Zlib;

[Nullable(0)]
[NullableContext(1)]
public class GZipStream : Stream
{
	internal static readonly DateTime _unixEpoch; //Field offset: 0x0
	internal static readonly Encoding iso8859dash1; //Field offset: 0x8
	public Nullable<DateTime> LastModified; //Field offset: 0x28
	private int _headerByteCount; //Field offset: 0x38
	internal ZlibBaseStream _baseStream; //Field offset: 0x40
	private bool _disposed; //Field offset: 0x48
	private bool _firstReadDone; //Field offset: 0x49
	private string _FileName; //Field offset: 0x50
	private string _Comment; //Field offset: 0x58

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

	public string Comment
	{
		 get { } //Length: 8
		 set { } //Length: 96
	}

	public string FileName
	{
		 get { } //Length: 8
		 set { } //Length: 436
	}

	public virtual long Length
	{
		 get { } //Length: 56
	}

	public virtual long Position
	{
		 get { } //Length: 96
		 set { } //Length: 56
	}

	private static GZipStream() { }

	private int EmitHeader() { }

	public virtual void Flush() { }

	public virtual bool get_CanRead() { }

	public virtual bool get_CanSeek() { }

	public virtual bool get_CanWrite() { }

	public string get_Comment() { }

	public string get_FileName() { }

	public virtual long get_Length() { }

	public virtual long get_Position() { }

	public virtual int Read(Byte[] buffer, int offset, int count) { }

	public virtual long Seek(long offset, SeekOrigin origin) { }

	public void set_Comment(string value) { }

	public void set_FileName(string value) { }

	public virtual void set_Position(long value) { }

	public virtual void SetLength(long value) { }

	public virtual void Write(Byte[] buffer, int offset, int count) { }

}

