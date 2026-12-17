namespace Core5.Wrappers;

internal sealed class WrapperEnumeratorValues : IEnumerator<Object>, IEnumerator, IDisposable
{
	[Nullable(1)]
	private readonly IEnumerator<Value> _list; //Field offset: 0x10

	[Nullable(2)]
	public override object Current
	{
		[NullableContext(2)]
		 get { } //Length: 160
	}

	[NullableContext(1)]
	public WrapperEnumeratorValues(IEnumerator<Value> list) { }

	public override void Dispose() { }

	[NullableContext(2)]
	public override object get_Current() { }

	public override bool MoveNext() { }

	public override void Reset() { }

}

