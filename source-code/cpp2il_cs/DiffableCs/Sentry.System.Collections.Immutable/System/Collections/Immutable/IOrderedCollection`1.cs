namespace System.Collections.Immutable;

[DefaultMember("Item")]
[NullableContext(1)]
internal interface IOrderedCollection : IEnumerable<T>, IEnumerable
{

	public int Count
	{
		 get { } //Length: 0
	}

	public T Item
	{
		 get { } //Length: 0
	}

	public int get_Count() { }

	public T get_Item(int index) { }

}

