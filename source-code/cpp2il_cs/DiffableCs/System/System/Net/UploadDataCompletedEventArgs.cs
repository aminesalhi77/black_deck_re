namespace System.Net;

public class UploadDataCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly Byte[] _result; //Field offset: 0x28

	public Byte[] Result
	{
		 get { } //Length: 28
	}

	internal UploadDataCompletedEventArgs(Byte[] result, Exception exception, bool cancelled, object userToken) { }

	internal UploadDataCompletedEventArgs() { }

	public Byte[] get_Result() { }

}

