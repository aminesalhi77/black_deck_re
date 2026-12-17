namespace Core5.Wrappers;

[Nullable(0)]
[NullableContext(1)]
public sealed class WrapperEnumeratorKeys : IEnumerator<String>, IEnumerator, IDisposable
{
	private readonly IEnumerator<UInt32> _enumerator; //Field offset: 0x10

	public override string Current
	{
		 get { } //Length: 212
	}

	private override object System.Collections.IEnumerator.Current
	{
		private get { } //Length: 4
	}

	public WrapperEnumeratorKeys(IEnumerator<UInt32> enumerator) { }

	public override void Dispose() { }

	public override string get_Current() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	private override object System.Collections.IEnumerator.get_Current() { }

}

