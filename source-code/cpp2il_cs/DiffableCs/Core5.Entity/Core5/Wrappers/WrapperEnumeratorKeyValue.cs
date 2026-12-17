namespace Core5.Wrappers;

internal sealed class WrapperEnumeratorKeyValue : IEnumerator<KeyValuePair`2<String, Object>>, IEnumerator, IDisposable
{
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	private readonly IEnumerator<KeyValuePair`2<UInt32, Value>> _enumerator; //Field offset: 0x10

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
	public override KeyValuePair<String, Object> Current
	{
		 get { } //Length: 416
	}

	[Nullable(1)]
	private override object System.Collections.IEnumerator.Current
	{
		[NullableContext(1)]
		private get { } //Length: 212
	}

	public WrapperEnumeratorKeyValue(IEnumerator<KeyValuePair`2<UInt32, Value>> enumerator) { }

	public override void Dispose() { }

	public override KeyValuePair<String, Object> get_Current() { }

	public override bool MoveNext() { }

	public override void Reset() { }

	[NullableContext(1)]
	private override object System.Collections.IEnumerator.get_Current() { }

}

