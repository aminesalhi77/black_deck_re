namespace System;

[DebuggerDisplay("{ToString(),raw}")]
[DebuggerDisplay("{ToString(),raw}")]
[DebuggerTypeProxy(typeof(SpanDebugView`1))]
[DebuggerTypeProxy(typeof(SpanDebugView`1))]
[DefaultMember("Item")]
[IsByRefLike]
[IsReadOnly]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
internal struct Span
{
	private readonly Pinnable<T> _pinnable; //Field offset: 0x0
	private readonly IntPtr _byteOffset; //Field offset: 0x0
	private readonly int _length; //Field offset: 0x0

	internal IntPtr ByteOffset
	{
		internal get { } //Length: 8
	}

	public bool IsEmpty
	{
		 get { } //Length: 16
	}

	public T Item
	{
		 get { } //Length: 80
	}

	public int Length
	{
		 get { } //Length: 8
	}

	internal Pinnable<T> Pinnable
	{
		internal get { } //Length: 8
	}

	public Span`1(T[] array) { }

	public Span`1(T[] array, int start, int length) { }

	[CLSCompliant(False)]
	public Span`1(Void* pointer, int length) { }

	internal Span`1(Pinnable<T> pinnable, IntPtr byteOffset, int length) { }

	public void Clear() { }

	public void CopyTo(Span<T> destination) { }

	internal static Span<T> Create(T[] array, int start) { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	internal T DangerousGetPinnableReference() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("Equals() on Span will always throw an exception. Use == instead.")]
	public virtual bool Equals(object obj) { }

	public void Fill(T value) { }

	internal IntPtr get_ByteOffset() { }

	public bool get_IsEmpty() { }

	public T get_Item(int index) { }

	public int get_Length() { }

	internal Pinnable<T> get_Pinnable() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("GetHashCode() on Span will always throw an exception.")]
	public virtual int GetHashCode() { }

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	public T GetPinnableReference() { }

	public static Span<T> op_Implicit(T[] array) { }

	public static ReadOnlySpan<T> op_Implicit(Span<T> span) { }

	public Span<T> Slice(int start) { }

	public Span<T> Slice(int start, int length) { }

	public T[] ToArray() { }

	public virtual string ToString() { }

	public bool TryCopyTo(Span<T> destination) { }

}

