using System.ComponentModel;

namespace System.Net;

public class UploadStringCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly string _result;

	public string Result => null;

	internal UploadStringCompletedEventArgs(string result, Exception exception, bool cancelled, object userToken)
	{
	}

	internal UploadStringCompletedEventArgs()
	{
	}
}
