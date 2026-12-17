namespace System;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(MemoryDebugView`1))]
[IsReadOnly]
internal struct Memory
{
	private readonly object _object; //Field offset: 0x0
	private readonly int _index; //Field offset: 0x0
	private readonly int _length; //Field offset: 0x0

	public int Length
	{
		 get { } //Length: 12
	}

	public Span<T> Span
	{
		 get { } //Length: 1092
	}

	internal Memory`1(T[] array, int start) { }

	public Memory`1(T[] array, int start, int length) { }

	internal Memory`1(MemoryManager<T> manager, int length) { }

	internal Memory`1(object obj, int start, int length) { }

	private static int CombineHashCodes(int left, int right) { }

	private static int CombineHashCodes(int h1, int h2, int h3) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public virtual bool Equals(object obj) { }

	public bool Equals(Memory<T> other) { }

	public int get_Length() { }

	public Span<T> get_Span() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public virtual int GetHashCode() { }

	public static ReadOnlyMemory<T> op_Implicit(Memory<T> memory) { }

	public Memory<T> Slice(int start, int length) { }

	public virtual string ToString() { }

}

