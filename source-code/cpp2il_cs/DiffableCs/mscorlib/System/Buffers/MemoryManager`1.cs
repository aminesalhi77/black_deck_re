namespace System.Buffers;

public abstract class MemoryManager
{

	public override Memory<T> Memory
	{
		 get { } //Length: 92
	}

	public override Memory<T> get_Memory() { }

	public abstract Span<T> GetSpan() { }

	public abstract MemoryHandle Pin(int elementIndex = 0) { }

	protected private override bool TryGetArray(out ArraySegment<T>& segment) { }

}

