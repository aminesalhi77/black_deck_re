using System.ComponentModel;

namespace System.Net;

public class DownloadDataCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly byte[] _result;

	public byte[] Result => null;

	internal DownloadDataCompletedEventArgs(byte[] result, Exception exception, bool cancelled, object userToken)
	{
	}

	internal DownloadDataCompletedEventArgs()
	{
	}
}
