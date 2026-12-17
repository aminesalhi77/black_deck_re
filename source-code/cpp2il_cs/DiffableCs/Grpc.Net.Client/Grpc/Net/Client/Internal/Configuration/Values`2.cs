namespace Grpc.Net.Client.Internal.Configuration;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal sealed class Values : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IConfigValue
{
	internal readonly IList<TInner> Inner; //Field offset: 0x0
	private readonly IList<T> _values; //Field offset: 0x0
	internal readonly Func<T, TInner> _convertTo; //Field offset: 0x0
	internal readonly Func<TInner, T> _convertFrom; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 136
	}

	private override object Grpc.Net.Client.Internal.Configuration.IConfigValue.Inner
	{
		private get { } //Length: 8
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 140
	}

	public override T Item
	{
		 get { } //Length: 152
		 set { } //Length: 348
	}

	public Values`2(IList<TInner> inner, Func<T, TInner> convertTo, Func<TInner, T> convertFrom) { }

	public override void Add(T item) { }

	public override void Clear() { }

	public override bool Contains(T item) { }

	public override void CopyTo(T[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override T get_Item(int index) { }

	public override IEnumerator<T> GetEnumerator() { }

	private override object Grpc.Net.Client.Internal.Configuration.IConfigValue.get_Inner() { }

	public override int IndexOf(T item) { }

	public override void Insert(int index, T item) { }

	public override bool Remove(T item) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, T value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

