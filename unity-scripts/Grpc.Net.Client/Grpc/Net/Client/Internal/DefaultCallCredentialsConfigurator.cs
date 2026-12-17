using System.Collections.Generic;
using Grpc.Core;

namespace Grpc.Net.Client.Internal;

internal sealed class DefaultCallCredentialsConfigurator : CallCredentialsConfiguratorBase
{
	public AsyncAuthInterceptor? Interceptor { get; private set; }

	public IReadOnlyList<CallCredentials>? CompositeCredentials { get; private set; }

	public AuthInterceptorContext? CachedContext { get; set; }

	public void ResetPerCallCredentialState()
	{
	}
}
