namespace System.Net;

internal class ReceiveState
{
	private const int bufferSize = 1024; //Field offset: 0x0
	internal ResponseDescription Resp; //Field offset: 0x10
	internal int ValidThrough; //Field offset: 0x18
	internal Byte[] Buffer; //Field offset: 0x20
	internal CommandStream Connection; //Field offset: 0x28

	internal ReceiveState(CommandStream connection) { }

}

