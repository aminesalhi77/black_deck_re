namespace Grpc.Core;

[Nullable(0)]
[NullableContext(1)]
public abstract class ChannelCredentials
{
	[NullableContext(0)]
	private sealed class InsecureCredentials : ChannelCredentials
	{

		public InsecureCredentials() { }

		[NullableContext(1)]
		public virtual void InternalPopulateConfiguration(ChannelCredentialsConfiguratorBase configurator, object state) { }

	}

	private static readonly ChannelCredentials InsecureInstance; //Field offset: 0x0
	private static readonly ChannelCredentials SecureSslInstance; //Field offset: 0x8

	private static ChannelCredentials() { }

	public ChannelCredentials() { }

	public abstract void InternalPopulateConfiguration(ChannelCredentialsConfiguratorBase configurator, object state) { }

}

