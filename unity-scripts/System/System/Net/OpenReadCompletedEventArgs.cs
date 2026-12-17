using System.ComponentModel;
using System.IO;

namespace System.Net;

public class OpenReadCompletedEventArgs : AsyncCompletedEventArgs
{
	private readonly Stream _result;

	public Stream Result => null;

	internal OpenReadCompletedEventArgs(Stream result, Exception exception, bool cancelled, object userToken)
	{
	}

	internal OpenReadCompletedEventArgs()
	{
	}
}
