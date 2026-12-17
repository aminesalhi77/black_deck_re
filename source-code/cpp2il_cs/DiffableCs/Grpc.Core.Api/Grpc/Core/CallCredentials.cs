namespace Grpc.Core;

[Nullable(0)]
[NullableContext(1)]
public abstract class CallCredentials
{

	public abstract void InternalPopulateConfiguration(CallCredentialsConfiguratorBase configurator, object state) { }

}

