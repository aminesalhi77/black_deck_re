using System.Reflection.Metadata;

namespace System.Reflection.Internal;

internal abstract class AbstractMemoryBlock : IDisposable
{
	public unsafe abstract byte* Pointer { get; }

	public abstract int Size { get; }

	public BlobReader GetReader()
	{
		return default;
	}

	public abstract void Dispose();
}
