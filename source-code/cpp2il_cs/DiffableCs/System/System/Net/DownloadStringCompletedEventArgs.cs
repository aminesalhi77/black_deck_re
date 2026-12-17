namespace System.Net;

public class DownloadStringCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly string _result; //Field offset: 0x28

	public string Result
	{
		 get { } //Length: 28
	}

	internal DownloadStringCompletedEventArgs(string result, Exception exception, bool cancelled, object userToken) { }

	internal DownloadStringCompletedEventArgs() { }

	public string get_Result() { }

}

