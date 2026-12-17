using System;

namespace Cysharp.Threading.Tasks;

public abstract class ChannelWriter<T> where T : notnull
{
	public abstract bool TryWrite(T item);

	public abstract bool TryComplete(Exception error = null);
}
