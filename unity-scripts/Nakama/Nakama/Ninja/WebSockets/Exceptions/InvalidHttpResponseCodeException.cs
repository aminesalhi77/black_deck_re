using System;

namespace Nakama.Ninja.WebSockets.Exceptions;

[Serializable]
public class InvalidHttpResponseCodeException : Exception
{
	private string ResponseCode { set; }

	private string ResponseHeader { set; }

	private string ResponseDetails { set; }

	public InvalidHttpResponseCodeException()
	{
	}

	public InvalidHttpResponseCodeException(string responseCode, string responseDetails, string responseHeader)
	{
	}
}
