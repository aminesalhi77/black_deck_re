using System.Collections.Generic;

namespace Grpc.Net.Client.Configuration;

public sealed class PickFirstConfig : LoadBalancingConfig
{
	internal PickFirstConfig(IDictionary<string, object> inner)
		: base(null)
	{
	}
}
