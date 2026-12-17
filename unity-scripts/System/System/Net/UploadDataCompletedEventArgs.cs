using System.ComponentModel;

namespace System.Net;

public class UploadDataCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly byte[] _result;

	public byte[] Result => null;

	internal UploadDataCompletedEventArgs(byte[] result, Exception exception, bool cancelled, object userToken)
	{
	}

	internal UploadDataCompletedEventArgs()
	{
	}
}
