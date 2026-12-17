using System.Collections.Generic;

namespace Grpc.Net.Client.Configuration;

public sealed class RetryThrottlingPolicy : ConfigObject
{
	public int? MaxTokens => null;

	public double? TokenRatio => null;

	internal RetryThrottlingPolicy(IDictionary<string, object> inner)
	{
	}
}
