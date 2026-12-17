using System.IO;
using System.Runtime.InteropServices;

namespace System.Net;

internal class RequestStream : Stream
{
	private byte[] buffer;

	private int offset;

	private int length;

	private long remaining_body;

	private bool disposed;

	private Stream stream;

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length => 0L;

	public override long Position
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	internal RequestStream(Stream stream, byte[] buffer, int offset, int length)
	{
	}

	internal RequestStream(Stream stream, byte[] buffer, int offset, int length, long contentlength)
	{
	}

	public override void Close()
	{
	}

	public override void Flush()
	{
	}

	private int FillFromBuffer(byte[] buffer, int off, int count)
	{
		return 0;
	}

	public override int Read([In][Out] byte[] buffer, int offset, int count)
	{
		return 0;
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback cback, object state)
	{
		return null;
	}

	public override int EndRead(IAsyncResult ares)
	{
		return 0;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return 0L;
	}

	public override void SetLength(long value)
	{
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback cback, object state)
	{
		return null;
	}

	public override void EndWrite(IAsyncResult async_result)
	{
	}
}
