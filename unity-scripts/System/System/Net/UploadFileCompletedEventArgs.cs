using System.ComponentModel;

namespace System.Net;

public class UploadFileCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly byte[] _result;

	public byte[] Result => null;

	internal UploadFileCompletedEventArgs(byte[] result, Exception exception, bool cancelled, object userToken)
	{
	}

	internal UploadFileCompletedEventArgs()
	{
	}
}
