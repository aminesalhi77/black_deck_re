namespace Nakama.Ninja.WebSockets.Internal;

internal class WebSocketReadCursor
{
	public WebSocketFrame WebSocketFrame { get; private set; }

	public int NumBytesRead { get; private set; }

	public int NumBytesLeftToRead { get; private set; }

	public WebSocketReadCursor(WebSocketFrame frame, int numBytesRead, int numBytesLeftToRead)
	{
	}
}
