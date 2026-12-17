namespace Grpc.Net.Client.Internal;

internal sealed class SystemClock : ISystemClock
{
	[Nullable(1)]
	public static readonly SystemClock Instance; //Field offset: 0x0

	public override DateTime UtcNow
	{
		 get { } //Length: 80
	}

	private static SystemClock() { }

	public SystemClock() { }

	public override DateTime get_UtcNow() { }

}

