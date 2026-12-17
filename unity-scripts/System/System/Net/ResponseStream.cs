using System.IO;
using System.Runtime.InteropServices;

namespace System.Net;

internal class ResponseStream : Stream
{
	private HttpListenerResponse response;

	private bool ignore_errors;

	private bool disposed;

	private bool trailer_sent;

	private Stream stream;

	private static byte[] crlf;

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

	internal ResponseStream(Stream stream, HttpListenerResponse response, bool ignore_errors)
	{
	}

	public override void Close()
	{
	}

	private MemoryStream GetHeaders(bool closing)
	{
		return null;
	}

	public override void Flush()
	{
	}

	private static byte[] GetChunkSizeBytes(int size, bool final)
	{
		return null;
	}

	internal void InternalWrite(byte[] buffer, int offset, int count)
	{
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback cback, object state)
	{
		return null;
	}

	public override void EndWrite(IAsyncResult ares)
	{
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
}
