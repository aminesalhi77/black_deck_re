namespace Cysharp.Threading.Tasks;

public static class Channel
{
	public static Channel<T> CreateSingleConsumerUnbounded<T>() where T : notnull
	{
		return null;
	}
}
public abstract class Channel<TWrite, TRead> where TWrite : notnull where TRead : notnull
{
	public ChannelReader<TRead> Reader { get; protected set; }

	public ChannelWriter<TWrite> Writer { get; protected set; }
}
public abstract class Channel<T> : Channel<T, T>
{
}
