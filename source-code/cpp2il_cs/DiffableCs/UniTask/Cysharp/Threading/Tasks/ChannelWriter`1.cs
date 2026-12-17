namespace Cysharp.Threading.Tasks;

[Nullable(0)]
[NullableContext(1)]
public abstract class ChannelWriter
{

	protected ChannelWriter`1() { }

	public abstract bool TryComplete(Exception error = null) { }

	public abstract bool TryWrite(T item) { }

}

