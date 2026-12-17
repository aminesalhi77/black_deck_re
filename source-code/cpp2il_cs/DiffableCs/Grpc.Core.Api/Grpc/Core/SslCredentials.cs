namespace Grpc.Core;

[Nullable(0)]
[NullableContext(2)]
public sealed class SslCredentials : ChannelCredentials
{
	private readonly string rootCertificates; //Field offset: 0x10
	private readonly KeyCertificatePair keyCertificatePair; //Field offset: 0x18
	private readonly VerifyPeerCallback verifyPeerCallback; //Field offset: 0x20

	public SslCredentials() { }

	public SslCredentials(string rootCertificates, KeyCertificatePair keyCertificatePair, VerifyPeerCallback verifyPeerCallback) { }

	[NullableContext(1)]
	public virtual void InternalPopulateConfiguration(ChannelCredentialsConfiguratorBase configurator, object state) { }

}

