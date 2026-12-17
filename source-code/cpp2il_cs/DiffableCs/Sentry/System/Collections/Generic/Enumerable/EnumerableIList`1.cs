namespace System.Collections.Generic.Enumerable;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal struct EnumerableIList : IEnumerable<T>, IEnumerable, IList<T>, ICollection<T>
{
	private readonly IList<T> _list; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 148
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 152
	}

	public override T Item
	{
		 get { } //Length: 164
		 set { } //Length: 176
	}

	public EnumerableIList`1(IList<T> list) { }

	public override void Add(T item) { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override T get_Item(int index) { }

	public override EnumeratorIList<T> GetEnumerator() { }

	public override int IndexOf(T item) { }

	public override void Insert(int index, T item) { }

	public static EnumerableIList<T> op_Implicit(List<T> list) { }

	public override bool Remove(T item) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, T value) { }

	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

