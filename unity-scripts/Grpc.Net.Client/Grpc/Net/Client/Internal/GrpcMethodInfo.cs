using System;
using Grpc.Net.Client.Configuration;

namespace Grpc.Net.Client.Internal;

internal sealed class GrpcMethodInfo
{
	public GrpcCallScope LogScope { get; }

	public Uri CallUri { get; }

	public MethodConfigInfo? MethodConfig { get; }

	public GrpcMethodInfo(GrpcCallScope logScope, Uri callUri, MethodConfig? methodConfig)
	{
	}

	private MethodConfigInfo? CreateMethodConfig(MethodConfig? methodConfig)
	{
		return null;
	}

	internal static RetryPolicyInfo CreateRetryPolicy(RetryPolicy r)
	{
		return null;
	}

	internal static HedgingPolicyInfo CreateHedgingPolicy(HedgingPolicy h)
	{
		return null;
	}
}
