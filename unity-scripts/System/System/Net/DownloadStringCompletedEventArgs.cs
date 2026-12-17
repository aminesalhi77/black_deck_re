using System.ComponentModel;

namespace System.Net;

public class DownloadStringCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly string _result;

	public string Result => null;

	internal DownloadStringCompletedEventArgs(string result, Exception exception, bool cancelled, object userToken)
	{
	}

	internal DownloadStringCompletedEventArgs()
	{
	}
}
