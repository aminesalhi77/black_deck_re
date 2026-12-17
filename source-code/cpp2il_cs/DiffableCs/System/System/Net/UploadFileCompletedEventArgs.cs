namespace System.Net;

public class UploadFileCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly Byte[] _result; //Field offset: 0x28

	public Byte[] Result
	{
		 get { } //Length: 28
	}

	internal UploadFileCompletedEventArgs(Byte[] result, Exception exception, bool cancelled, object userToken) { }

	internal UploadFileCompletedEventArgs() { }

	public Byte[] get_Result() { }

}

