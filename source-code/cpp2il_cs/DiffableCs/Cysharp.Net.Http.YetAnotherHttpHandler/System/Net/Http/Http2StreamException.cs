namespace System.Net.Http;

internal class Http2StreamException : Exception
{

	[NullableContext(1)]
	public Http2StreamException(string message, Exception innerException) { }

}

