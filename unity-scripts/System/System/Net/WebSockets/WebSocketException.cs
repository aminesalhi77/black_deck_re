using System.ComponentModel;
using System.Runtime.Serialization;

namespace System.Net.WebSockets;

[Serializable]
public sealed class WebSocketException : Win32Exception
{
	private readonly WebSocketError _webSocketErrorCode;

	public override int ErrorCode => 0;

	public WebSocketException()
	{
	}

	public WebSocketException(WebSocketError error)
	{
	}

	public WebSocketException(WebSocketError error, string message)
	{
	}

	public WebSocketException(WebSocketError error, Exception innerException)
	{
	}

	public WebSocketException(WebSocketError error, string message, Exception innerException)
	{
	}

	public WebSocketException(int nativeError)
	{
	}

	public WebSocketException(string message)
	{
	}

	public WebSocketException(string message, Exception innerException)
	{
	}

	private WebSocketException(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	private static string GetErrorMessage(WebSocketError error)
	{
		return null;
	}

	private void SetErrorCodeOnError(int nativeError)
	{
	}

	private static bool Succeeded(int hr)
	{
		return false;
	}
}
