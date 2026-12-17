using System.Collections.Generic;
using Grpc.Net.Client.Internal.Configuration;

namespace Grpc.Net.Client.Configuration;

public sealed class ServiceConfig : ConfigObject
{
	private ConfigProperty<Values<MethodConfig, object>, IList<object>> _methods;

	private ConfigProperty<Values<LoadBalancingConfig, object>, IList<object>> _loadBalancingConfigs;

	private ConfigProperty<RetryThrottlingPolicy, IDictionary<string, object>> _retryThrottling;

	public IList<MethodConfig> MethodConfigs => null;

	public RetryThrottlingPolicy? RetryThrottling => null;

	private static LoadBalancingConfig CreateLoadBalancingConfig(IDictionary<string, object> s)
	{
		return null;
	}
}
