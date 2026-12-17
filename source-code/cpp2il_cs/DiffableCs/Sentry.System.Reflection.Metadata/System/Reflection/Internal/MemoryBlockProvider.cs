namespace System.Reflection.Internal;

[Nullable(0)]
[NullableContext(1)]
internal abstract class MemoryBlockProvider : IDisposable
{

	public abstract int Size
	{
		 get { } //Length: 0
	}

	protected MemoryBlockProvider() { }

	protected abstract void Dispose(bool disposing) { }

	public override void Dispose() { }

	public abstract int get_Size() { }

	public AbstractMemoryBlock GetMemoryBlock(int start, int size) { }

	protected abstract AbstractMemoryBlock GetMemoryBlockImpl(int start, int size) { }

	public abstract Stream GetStream(out StreamConstraints constraints) { }

}

