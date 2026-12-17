namespace System;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(MemoryDebugView`1))]
[IsReadOnly]
public struct ReadOnlyMemory : IEquatable<ReadOnlyMemory`1<T>>
{
	private readonly object _object; //Field offset: 0x0
	private readonly int _index; //Field offset: 0x0
	private readonly int _length; //Field offset: 0x0

	public bool IsEmpty
	{
		 get { } //Length: 16
	}

	public int Length
	{
		 get { } //Length: 12
	}

	public ReadOnlySpan<T> Span
	{
		 get { } //Length: 876
	}

	public ReadOnlyMemory`1(T[] array) { }

	public ReadOnlyMemory`1(T[] array, int start, int length) { }

	internal ReadOnlyMemory`1(object obj, int start, int length) { }

	private static int CombineHashCodes(int left, int right) { }

	private static int CombineHashCodes(int h1, int h2, int h3) { }

	public void CopyTo(Memory<T> destination) { }

	public override bool Equals(ReadOnlyMemory<T> other) { }

	public virtual bool Equals(object obj) { }

	public bool get_IsEmpty() { }

	public int get_Length() { }

	public ReadOnlySpan<T> get_Span() { }

	public virtual int GetHashCode() { }

	internal object GetObjectStartLength(out int start, out int length) { }

	public static ReadOnlyMemory<T> op_Implicit(ArraySegment<T> segment) { }

	public static ReadOnlyMemory<T> op_Implicit(T[] array) { }

	public ReadOnlyMemory<T> Slice(int start) { }

	public ReadOnlyMemory<T> Slice(int start, int length) { }

	public T[] ToArray() { }

	public virtual string ToString() { }

}

