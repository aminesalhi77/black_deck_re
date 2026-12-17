using System;
using System.Collections.Generic;
using System.Threading;

namespace Nakama;

internal class RetryHistory
{
	public RetryConfiguration Configuration { get; }

	public List<Retry> Retries { get; }

	public CancellationToken? UserCancelToken { get; }

	public Random Random { get; }

	public RetryHistory(ISession session, RetryConfiguration configuration, CancellationToken? userCancelToken)
	{
	}

	public RetryHistory(string jitterHashKey, RetryConfiguration configuration, CancellationToken? userCancelToken)
	{
	}
}
