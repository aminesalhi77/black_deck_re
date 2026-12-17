namespace Grpc.Core;

public class WriteOptions
{
	[Nullable(1)]
	public static readonly WriteOptions Default; //Field offset: 0x0
	private readonly WriteFlags flags; //Field offset: 0x10

	public WriteFlags Flags
	{
		 get { } //Length: 8
	}

	private static WriteOptions() { }

	public WriteOptions(WriteFlags flags = 0) { }

	public WriteFlags get_Flags() { }

}

