using System;
using System.Collections.Generic;
using Grpc.Core;
using Grpc.Net.Client.Internal.Configuration;

namespace Grpc.Net.Client.Configuration;

public sealed class RetryPolicy : ConfigObject
{
	private ConfigProperty<Values<StatusCode, object>, IList<object>> _retryableStatusCodes;

	public int? MaxAttempts
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public TimeSpan? InitialBackoff
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public TimeSpan? MaxBackoff
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public double? BackoffMultiplier
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public IList<StatusCode> RetryableStatusCodes => null;

	public RetryPolicy()
	{
	}

	internal RetryPolicy(IDictionary<string, object> inner)
	{
	}
}
