namespace Nakama.Ninja.WebSockets.Exceptions;

public class InvalidHttpResponseCodeException : Exception
{
	[CompilerGenerated]
	private string <ResponseCode>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private string <ResponseHeader>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private string <ResponseDetails>k__BackingField; //Field offset: 0xA0

	private string ResponseCode
	{
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private string ResponseDetails
	{
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private string ResponseHeader
	{
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public InvalidHttpResponseCodeException() { }

	public InvalidHttpResponseCodeException(string responseCode, string responseDetails, string responseHeader) { }

	[CompilerGenerated]
	private void set_ResponseCode(string value) { }

	[CompilerGenerated]
	private void set_ResponseDetails(string value) { }

	[CompilerGenerated]
	private void set_ResponseHeader(string value) { }

}

