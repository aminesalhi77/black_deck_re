namespace Core5.Wrappers;

[Nullable(0)]
[NullableContext(1)]
public sealed class WrapperCollectionKeys : ICollection<String>, IEnumerable<String>, IEnumerable
{
	private readonly ICollection<UInt32> _collection; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 160
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 164
	}

	public WrapperCollectionKeys(ICollection<UInt32> collection) { }

	public override void Add(string keyName) { }

	public override void Clear() { }

	public override bool Contains(string item) { }

	public override void CopyTo(String[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override IEnumerator<String> GetEnumerator() { }

	public override bool Remove(string item) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

