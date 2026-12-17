namespace System.Net;

public class DownloadDataCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly Byte[] _result; //Field offset: 0x28

	public Byte[] Result
	{
		 get { } //Length: 28
	}

	internal DownloadDataCompletedEventArgs(Byte[] result, Exception exception, bool cancelled, object userToken) { }

	internal DownloadDataCompletedEventArgs() { }

	public Byte[] get_Result() { }

}

