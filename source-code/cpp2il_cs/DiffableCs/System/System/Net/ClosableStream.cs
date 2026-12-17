namespace System.Net;

internal class ClosableStream : DelegatedStream
{
	private readonly EventHandler _onClose; //Field offset: 0x38
	private int _closed; //Field offset: 0x40

	internal ClosableStream(Stream stream, EventHandler onClose) { }

	public virtual void Close() { }

}

