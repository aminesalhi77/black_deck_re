namespace System.Net;

public class UploadValuesCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly Byte[] _result; //Field offset: 0x28

	public Byte[] Result
	{
		 get { } //Length: 28
	}

	internal UploadValuesCompletedEventArgs(Byte[] result, Exception exception, bool cancelled, object userToken) { }

	internal UploadValuesCompletedEventArgs() { }

	public Byte[] get_Result() { }

}

