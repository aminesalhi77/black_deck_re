namespace Grpc.Core;

[Nullable(0)]
[NullableContext(1)]
public abstract class ChannelCredentialsConfiguratorBase
{

	protected ChannelCredentialsConfiguratorBase() { }

	public abstract void SetInsecureCredentials(object state) { }

	[NullableContext(2)]
	public abstract void SetSslCredentials(object state, string rootCertificates, KeyCertificatePair keyCertificatePair, VerifyPeerCallback verifyPeerCallback) { }

}

