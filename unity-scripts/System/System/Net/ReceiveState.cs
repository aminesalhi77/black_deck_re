namespace System.Net;

internal class ReceiveState
{
	private const int bufferSize = 1024;

	internal ResponseDescription Resp;

	internal int ValidThrough;

	internal byte[] Buffer;

	internal CommandStream Connection;

	internal ReceiveState(CommandStream connection)
	{
	}
}
