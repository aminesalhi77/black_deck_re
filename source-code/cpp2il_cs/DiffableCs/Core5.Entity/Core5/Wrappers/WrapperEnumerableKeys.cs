namespace Core5.Wrappers;

[Nullable(0)]
[NullableContext(1)]
public sealed class WrapperEnumerableKeys : IEnumerable<String>, IEnumerable
{
	private readonly IEnumerable<UInt32> _enumerable; //Field offset: 0x10

	public WrapperEnumerableKeys(IEnumerable<UInt32> enumerable) { }

	public override IEnumerator<String> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

