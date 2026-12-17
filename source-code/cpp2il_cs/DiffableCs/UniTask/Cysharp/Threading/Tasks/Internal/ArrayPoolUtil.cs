namespace Cysharp.Threading.Tasks.Internal;

[Nullable(0)]
[NullableContext(1)]
internal static class ArrayPoolUtil
{
	[Nullable(0)]
	internal struct RentArray : IDisposable
	{
		public readonly T[] Array; //Field offset: 0x0
		public readonly int Length; //Field offset: 0x0
		private ArrayPool<T> pool; //Field offset: 0x0

		public RentArray`1(T[] array, int length, ArrayPool<T> pool) { }

		public override void Dispose() { }

		public void DisposeManually(bool clearArray) { }

	}


	internal static void EnsureCapacity(ref T[] array, int index, ArrayPool<T> pool) { }

	private static void EnsureCapacityCore(ref T[] array, int index, ArrayPool<T> pool) { }

	public static RentArray<T> Materialize(IEnumerable<T> source) { }

}

