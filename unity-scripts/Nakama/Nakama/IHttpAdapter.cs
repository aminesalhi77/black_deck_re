using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Nakama;

public interface IHttpAdapter
{
	TransientExceptionDelegate TransientExceptionDelegate { get; }

	ILogger Logger { set; }

	Task<string> SendAsync(string method, Uri uri, IDictionary<string, string> headers, byte[] body, int timeoutSec = 3, CancellationToken? userCancelToken = null);
}
