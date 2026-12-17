namespace System.Net;

public class OpenReadCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly Stream _result; //Field offset: 0x28

	public Stream Result
	{
		 get { } //Length: 28
	}

	internal OpenReadCompletedEventArgs(Stream result, Exception exception, bool cancelled, object userToken) { }

	internal OpenReadCompletedEventArgs() { }

	public Stream get_Result() { }

}

