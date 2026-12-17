namespace Core5.Wrappers;

[Nullable(0)]
[NullableContext(1)]
internal sealed class WrapperEnumerableValues : IEnumerable<Object>, IEnumerable
{
	private readonly IEnumerable<Value> _enumerable; //Field offset: 0x10

	public WrapperEnumerableValues(IEnumerable<Value> enumerable) { }

	public override IEnumerator<Object> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

