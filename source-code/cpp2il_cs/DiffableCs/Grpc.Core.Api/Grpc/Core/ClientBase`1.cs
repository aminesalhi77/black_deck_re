namespace Grpc.Core;

[Nullable(0)]
[NullableContext(1)]
public abstract class ClientBase : ClientBase
{

	protected ClientBase`1() { }

	protected ClientBase`1(ClientBaseConfiguration configuration) { }

	public ClientBase`1(ChannelBase channel) { }

	public ClientBase`1(CallInvoker callInvoker) { }

	protected abstract T NewInstance(ClientBaseConfiguration configuration) { }

}

