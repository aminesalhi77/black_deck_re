using System.ComponentModel;
using System.Runtime.Serialization;

namespace System.Net;

[Serializable]
public class HttpListenerException : Win32Exception
{
	public override int ErrorCode => 0;

	public HttpListenerException()
	{
	}

	public HttpListenerException(int errorCode)
	{
	}

	public HttpListenerException(int errorCode, string message)
	{
	}

	protected HttpListenerException(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}
}
