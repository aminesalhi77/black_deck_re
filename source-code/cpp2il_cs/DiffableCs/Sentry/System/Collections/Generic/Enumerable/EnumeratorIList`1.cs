namespace System.Collections.Generic.Enumerable;

[Nullable(0)]
[NullableContext(1)]
internal struct EnumeratorIList : IEnumerator<T>, IEnumerator, IDisposable
{
	private readonly IList<T> _list; //Field offset: 0x0
	private int _index; //Field offset: 0x0

	public override T Current
	{
		 get { } //Length: 168
	}

	[Nullable(2)]
	private override object System.Collections.IEnumerator.Current
	{
		[NullableContext(2)]
		private get { } //Length: 52
	}

	public EnumeratorIList`1(IList<T> list) { }

	public override void Dispose() { }

	public override T get_Current() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	[NullableContext(2)]
	private override object System.Collections.IEnumerator.get_Current() { }

}

