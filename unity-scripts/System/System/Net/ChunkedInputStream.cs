using System.IO;
using System.Runtime.InteropServices;

namespace System.Net;

internal class ChunkedInputStream : RequestStream
{
	private class ReadBufferState
	{
		public byte[] Buffer;

		public int Offset;

		public int Count;

		public int InitialCount;

		public HttpStreamAsyncResult Ares;

		public ReadBufferState(byte[] buffer, int offset, int count, HttpStreamAsyncResult ares)
		{
		}
	}

	private bool disposed;

	private MonoChunkParser decoder;

	private HttpListenerContext context;

	private bool no_more_data;

	public MonoChunkParser Decoder
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public ChunkedInputStream(HttpListenerContext context, Stream stream, byte[] buffer, int offset, int length)
		: base(null, null, 0, 0)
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

	private void OnRead(IAsyncResult base_ares)
	{
	}

	public override int EndRead(IAsyncResult ares)
	{
		return 0;
	}

	public override void Close()
	{
	}
}
