namespace System.Net;

public class OpenWriteCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly Stream _result; //Field offset: 0x28

	public Stream Result
	{
		 get { } //Length: 28
	}

	internal OpenWriteCompletedEventArgs(Stream result, Exception exception, bool cancelled, object userToken) { }

	internal OpenWriteCompletedEventArgs() { }

	public Stream get_Result() { }

}

