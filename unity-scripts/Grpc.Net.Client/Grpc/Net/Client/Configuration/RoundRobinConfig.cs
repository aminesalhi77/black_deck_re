using System.Collections.Generic;

namespace Grpc.Net.Client.Configuration;

public sealed class RoundRobinConfig : LoadBalancingConfig
{
	internal RoundRobinConfig(IDictionary<string, object> inner)
		: base(null)
	{
	}
}
