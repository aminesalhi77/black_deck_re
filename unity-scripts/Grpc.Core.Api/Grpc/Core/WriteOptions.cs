namespace Grpc.Core;

public class WriteOptions
{
	public static readonly WriteOptions Default;

	private readonly WriteFlags flags;

	public WriteFlags Flags => (WriteFlags)0;

	public WriteOptions(WriteFlags flags = (WriteFlags)0)
	{
	}
}
