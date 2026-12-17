using System.ComponentModel;

namespace System.Net;

public class UploadValuesCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly byte[] _result;

	public byte[] Result => null;

	internal UploadValuesCompletedEventArgs(byte[] result, Exception exception, bool cancelled, object userToken)
	{
	}

	internal UploadValuesCompletedEventArgs()
	{
	}
}
