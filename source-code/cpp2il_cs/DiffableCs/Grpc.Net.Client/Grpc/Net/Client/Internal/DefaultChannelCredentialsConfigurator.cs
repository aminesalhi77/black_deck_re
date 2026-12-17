namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class DefaultChannelCredentialsConfigurator : ChannelCredentialsConfiguratorBase
{
	private readonly bool _allowInsecureChannelCallCredentials; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<Boolean> <IsSecure>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<CallCredentials> <CallCredentials>k__BackingField; //Field offset: 0x18

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public List<CallCredentials> CallCredentials
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public private Nullable<Boolean> IsSecure
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public DefaultChannelCredentialsConfigurator(bool allowInsecureChannelCallCredentials) { }

	[CompilerGenerated]
	public List<CallCredentials> get_CallCredentials() { }

	[CompilerGenerated]
	public Nullable<Boolean> get_IsSecure() { }

	[CompilerGenerated]
	private void set_IsSecure(Nullable<Boolean> value) { }

	public virtual void SetInsecureCredentials(object state) { }

	[NullableContext(2)]
	public virtual void SetSslCredentials(object state, string rootCertificates, KeyCertificatePair keyCertificatePair, VerifyPeerCallback verifyPeerCallback) { }

}

