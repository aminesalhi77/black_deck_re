using System.IO;

namespace System.Net;

internal class ClosableStream : DelegatedStream
{
	private readonly EventHandler _onClose;

	private int _closed;

	internal ClosableStream(Stream stream, EventHandler onClose)
		: base(null)
	{
	}

	public override void Close()
	{
	}
}
