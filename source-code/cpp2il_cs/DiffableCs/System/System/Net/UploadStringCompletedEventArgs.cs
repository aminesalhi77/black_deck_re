namespace System.Net;

public class UploadStringCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly string _result; //Field offset: 0x28

	public string Result
	{
		 get { } //Length: 28
	}

	internal UploadStringCompletedEventArgs(string result, Exception exception, bool cancelled, object userToken) { }

	internal UploadStringCompletedEventArgs() { }

	public string get_Result() { }

}

