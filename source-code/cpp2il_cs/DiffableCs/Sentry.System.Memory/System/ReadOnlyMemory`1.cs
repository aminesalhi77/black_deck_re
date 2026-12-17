namespace System;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(MemoryDebugView`1))]
[IsReadOnly]
internal struct ReadOnlyMemory
{
	private readonly object _object; //Field offset: 0x0
	private readonly int _index; //Field offset: 0x0
	private readonly int _length; //Field offset: 0x0

	public static ReadOnlyMemory<T> Empty
	{
		 get { } //Length: 12
	}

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
		 get { } //Length: 1164
	}

	public ReadOnlyMemory`1(T[] array) { }

	public ReadOnlyMemory`1(T[] array, int start, int length) { }

	internal ReadOnlyMemory`1(object obj, int start, int length) { }

	private static int CombineHashCodes(int left, int right) { }

	private static int CombineHashCodes(int h1, int h2, int h3) { }

	public bool Equals(ReadOnlyMemory<T> other) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public virtual bool Equals(object obj) { }

	public static ReadOnlyMemory<T> get_Empty() { }

	public bool get_IsEmpty() { }

	public int get_Length() { }

	public ReadOnlySpan<T> get_Span() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public virtual int GetHashCode() { }

	internal object GetObjectStartLength(out int start, out int length) { }

	public static ReadOnlyMemory<T> op_Implicit(T[] array) { }

	public ReadOnlyMemory<T> Slice(int start, int length) { }

	public ReadOnlyMemory<T> Slice(int start) { }

	public T[] ToArray() { }

	public virtual string ToString() { }

}

