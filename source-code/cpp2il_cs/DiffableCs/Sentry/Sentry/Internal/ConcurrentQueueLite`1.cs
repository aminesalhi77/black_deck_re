namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class ConcurrentQueueLite
{
	private readonly List<T> _queue; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 208
	}

	public bool IsEmpty
	{
		 get { } //Length: 36
	}

	public ConcurrentQueueLite`1() { }

	public void Enqueue(T item) { }

	public int get_Count() { }

	public bool get_IsEmpty() { }

	[NullableContext(2)]
	public bool TryDequeue(out T item) { }

	[NullableContext(2)]
	public bool TryPeek(out T item) { }

}

