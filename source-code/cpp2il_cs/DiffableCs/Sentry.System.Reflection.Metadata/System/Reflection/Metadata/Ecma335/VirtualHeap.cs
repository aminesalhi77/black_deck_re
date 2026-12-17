namespace System.Reflection.Metadata.Ecma335;

[Nullable(0)]
[NullableContext(1)]
internal sealed class VirtualHeap : CriticalDisposableObject
{
	private struct PinnedBlob
	{
		public GCHandle Handle; //Field offset: 0x0
		public readonly int Length; //Field offset: 0x8

		public PinnedBlob(GCHandle handle, int length) { }

		public MemoryBlock GetMemoryBlock() { }

	}

	private Dictionary<UInt32, PinnedBlob> _blobs; //Field offset: 0x10

	private VirtualHeap() { }

	internal MemoryBlock AddBlob(uint rawHandle, Byte[] value) { }

	private Dictionary<UInt32, PinnedBlob> GetBlobs() { }

	internal static VirtualHeap GetOrCreateVirtualHeap(ref VirtualHeap lazyHeap) { }

	protected virtual void Release() { }

	public bool TryGetMemoryBlock(uint rawHandle, out MemoryBlock block) { }

}

