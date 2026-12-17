namespace System.Buffers;

internal abstract class MemoryManager
{

	public override Memory<T> Memory
	{
		 get { } //Length: 96
	}

	public override Memory<T> get_Memory() { }

	public abstract Span<T> GetSpan() { }

	protected private override bool TryGetArray(out ArraySegment<T>& segment) { }

}

