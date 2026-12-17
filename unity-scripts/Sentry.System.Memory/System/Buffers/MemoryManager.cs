namespace System.Buffers;

internal abstract class MemoryManager<T>
{
	public virtual Memory<T> Memory => default;

	public abstract Span<T> GetSpan();

	protected internal virtual bool TryGetArray(out ArraySegment<T> segment)
	{
		segment = default;
		return false;
	}
}
