using System.Collections.Generic;
using Grpc.Net.Client.Internal.Configuration;

namespace Grpc.Net.Client.Configuration;

public sealed class MethodConfig : ConfigObject
{
	private ConfigProperty<Values<MethodName, object>, IList<object>> _names;

	private ConfigProperty<RetryPolicy, IDictionary<string, object>> _retryPolicy;

	private ConfigProperty<HedgingPolicy, IDictionary<string, object>> _hedgingPolicy;

	public RetryPolicy? RetryPolicy
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public HedgingPolicy? HedgingPolicy => null;

	public IList<MethodName> Names => null;

	public MethodConfig()
	{
	}

	internal MethodConfig(IDictionary<string, object> inner)
	{
	}
}
