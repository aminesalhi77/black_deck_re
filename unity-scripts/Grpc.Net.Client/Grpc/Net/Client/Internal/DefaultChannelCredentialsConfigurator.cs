using System.Collections.Generic;
using Grpc.Core;

namespace Grpc.Net.Client.Internal;

internal sealed class DefaultChannelCredentialsConfigurator : ChannelCredentialsConfiguratorBase
{
	private readonly bool _allowInsecureChannelCallCredentials;

	public bool? IsSecure { get; private set; }

	public List<CallCredentials>? CallCredentials { get; }

	public DefaultChannelCredentialsConfigurator(bool allowInsecureChannelCallCredentials)
	{
	}

	public override void SetInsecureCredentials(object state)
	{
	}

	public override void SetSslCredentials(object state, string? rootCertificates, KeyCertificatePair? keyCertificatePair, VerifyPeerCallback? verifyPeerCallback)
	{
	}
}
