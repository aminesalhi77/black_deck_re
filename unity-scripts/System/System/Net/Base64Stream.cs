using System.IO;
using System.Net.Mime;

namespace System.Net;

internal sealed class Base64Stream : DelegatedStream, IEncodableStream
{
	private sealed class ReadAsyncResult : LazyAsyncResult
	{
		private readonly Base64Stream _parent;

		private readonly byte[] _buffer;

		private readonly int _offset;

		private readonly int _count;

		private int _read;

		private static readonly AsyncCallback s_onRead;

		internal ReadAsyncResult(Base64Stream parent, byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			: base(null, null, null)
		{
		}

		private bool CompleteRead(IAsyncResult result)
		{
			return false;
		}

		internal void Read()
		{
		}

		private static void OnRead(IAsyncResult result)
		{
		}

		internal static int End(IAsyncResult result)
		{
			return 0;
		}
	}

	private sealed class WriteAsyncResult : LazyAsyncResult
	{
		private static readonly AsyncCallback s_onWrite;

		private readonly Base64Stream _parent;

		private readonly byte[] _buffer;

		private readonly int _offset;

		private readonly int _count;

		private int _written;

		internal WriteAsyncResult(Base64Stream parent, byte[] buffer, int offset, int count, AsyncCallback callback, object state)
			: base(null, null, null)
		{
		}

		internal void Write()
		{
		}

		private void CompleteWrite(IAsyncResult result)
		{
		}

		private static void OnWrite(IAsyncResult result)
		{
		}

		internal static void End(IAsyncResult result)
		{
		}
	}

	private sealed class ReadStateInfo
	{
		internal byte Val { get; set; }

		internal byte Pos { get; set; }
	}

	private static readonly byte[] s_base64DecodeMap;

	private static readonly byte[] s_base64EncodeMap;

	private readonly int _lineLength;

	private readonly Base64WriteStateInfo _writeState;

	private ReadStateInfo _readState;

	private const int SizeOfBase64EncodedChar = 4;

	private const byte InvalidBase64Value = byte.MaxValue;

	private ReadStateInfo ReadState => null;

	internal Base64WriteStateInfo WriteState => null;

	internal Base64Stream(Stream stream, Base64WriteStateInfo writeStateInfo)
		: base(null)
	{
	}

	internal Base64Stream(Base64WriteStateInfo writeStateInfo)
		: base(null)
	{
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return null;
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return null;
	}

	public override void Close()
	{
	}

	public int DecodeBytes(byte[] buffer, int offset, int count)
	{
		return 0;
	}

	public int EncodeBytes(byte[] buffer, int offset, int count)
	{
		return 0;
	}

	internal int EncodeBytes(byte[] buffer, int offset, int count, bool dontDeferFinalBytes, bool shouldAppendSpaceToCRLF)
	{
		return 0;
	}

	public Stream GetStream()
	{
		return null;
	}

	public string GetEncodedString()
	{
		return null;
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		return 0;
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
	}

	public override void Flush()
	{
	}

	private void FlushInternal()
	{
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return 0;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
	}
}
