using System;
using System.Collections.Generic;
using Grpc.Core;
using Grpc.Net.Client.Internal.Configuration;

namespace Grpc.Net.Client.Configuration;

public sealed class HedgingPolicy : ConfigObject
{
	private readonly ConfigProperty<Values<StatusCode, object>, IList<object>> _nonFatalStatusCodes;

	public int? MaxAttempts => null;

	public TimeSpan? HedgingDelay => null;

	public IList<StatusCode> NonFatalStatusCodes => null;

	internal HedgingPolicy(IDictionary<string, object> inner)
	{
	}
}
