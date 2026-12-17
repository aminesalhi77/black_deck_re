namespace Cysharp.Threading.Tasks.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ArrayPool
{
	private static readonly T[] EmptyArray; //Field offset: 0x0
	public static readonly ArrayPool<T> Shared; //Field offset: 0x0
	private readonly MinimumQueue<T[]>[] buckets; //Field offset: 0x0
	private readonly SpinLock[] locks; //Field offset: 0x0

	private static ArrayPool`1() { }

	private ArrayPool`1() { }

	private static int CalculateSize(int size) { }

	private static int GetQueueIndex(int size) { }

	public T[] Rent(int minimumLength) { }

	public void Return(T[] array, bool clearArray = false) { }

}

