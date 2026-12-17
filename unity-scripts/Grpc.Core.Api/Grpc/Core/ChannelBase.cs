namespace Grpc.Core;

public abstract class ChannelBase
{
	private readonly string target;

	protected ChannelBase(string target)
	{
	}

	public abstract CallInvoker CreateCallInvoker();
}
