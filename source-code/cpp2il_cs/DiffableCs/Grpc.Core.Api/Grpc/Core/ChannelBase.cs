namespace Grpc.Core;

[Nullable(0)]
[NullableContext(1)]
public abstract class ChannelBase
{
	private readonly string target; //Field offset: 0x10

	protected ChannelBase(string target) { }

	public abstract CallInvoker CreateCallInvoker() { }

}

