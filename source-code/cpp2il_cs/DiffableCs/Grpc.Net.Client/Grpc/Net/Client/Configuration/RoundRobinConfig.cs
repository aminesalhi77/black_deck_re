namespace Grpc.Net.Client.Configuration;

public sealed class RoundRobinConfig : LoadBalancingConfig
{

	[NullableContext(1)]
	internal RoundRobinConfig(IDictionary<String, Object> inner) { }

}

