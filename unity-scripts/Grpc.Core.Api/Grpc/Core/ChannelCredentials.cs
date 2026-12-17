namespace Grpc.Core;

public abstract class ChannelCredentials
{
	private sealed class InsecureCredentials : ChannelCredentials
	{
		public override void InternalPopulateConfiguration(ChannelCredentialsConfiguratorBase configurator, object state)
		{
		}
	}

	private static readonly ChannelCredentials InsecureInstance;

	private static readonly ChannelCredentials SecureSslInstance;

	public ChannelCredentials()
	{
	}

	public abstract void InternalPopulateConfiguration(ChannelCredentialsConfiguratorBase configurator, object state);
}
