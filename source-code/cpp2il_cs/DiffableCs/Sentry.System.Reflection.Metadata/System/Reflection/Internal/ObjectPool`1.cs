namespace System.Reflection.Internal;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ObjectPool
{
	private struct Element
	{
		internal T Value; //Field offset: 0x0

	}

	private readonly Element<T>[] _items; //Field offset: 0x0
	private readonly Func<T> _factory; //Field offset: 0x0

	internal ObjectPool`1(Func<T> factory) { }

	internal ObjectPool`1(Func<T> factory, int size) { }

	internal T Allocate() { }

	private T CreateInstance() { }

	internal void Free(T obj) { }

}

