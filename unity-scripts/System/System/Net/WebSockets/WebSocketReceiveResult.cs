namespace System.Net.WebSockets;

public class WebSocketReceiveResult
{
	private readonly WebSocketCloseStatus? CloseStatus;

	private readonly string CloseStatusDescription;

	public int Count { get; }

	public bool EndOfMessage { get; }

	public WebSocketMessageType MessageType { get; }

	public WebSocketReceiveResult(int count, WebSocketMessageType messageType, bool endOfMessage)
	{
	}

	public WebSocketReceiveResult(int count, WebSocketMessageType messageType, bool endOfMessage, WebSocketCloseStatus? closeStatus, string closeStatusDescription)
	{
	}
}
