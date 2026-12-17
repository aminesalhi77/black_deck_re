namespace Grpc.Net.Client.Configuration;

public sealed class PickFirstConfig : LoadBalancingConfig
{

	[NullableContext(1)]
	internal PickFirstConfig(IDictionary<String, Object> inner) { }

}

