using System.ComponentModel;
using System.IO;

namespace System.Net;

public class OpenWriteCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly Stream _result;

	public Stream Result => null;

	internal OpenWriteCompletedEventArgs(Stream result, Exception exception, bool cancelled, object userToken)
	{
	}

	internal OpenWriteCompletedEventArgs()
	{
	}
}
