namespace System.Buffers;

[EventSource(Name = "System.Buffers.ArrayPoolEventSource")]
internal sealed class ArrayPoolEventSource : EventSource
{
	public enum BufferAllocatedReason
	{
		Pooled = 0,
		OverMaximumSize = 1,
		PoolExhausted = 2,
	}

	internal static readonly ArrayPoolEventSource Log; //Field offset: 0x0

	private static ArrayPoolEventSource() { }

	public ArrayPoolEventSource() { }

	[Event(2, Level = EventLevel::Informational (4))]
	internal void BufferAllocated(int bufferId, int bufferSize, int poolId, int bucketId, BufferAllocatedReason reason) { }

	[Event(1, Level = EventLevel::Verbose (5))]
	internal void BufferRented(int bufferId, int bufferSize, int poolId, int bucketId) { }

	[Event(3, Level = EventLevel::Verbose (5))]
	internal void BufferReturned(int bufferId, int bufferSize, int poolId) { }

}

