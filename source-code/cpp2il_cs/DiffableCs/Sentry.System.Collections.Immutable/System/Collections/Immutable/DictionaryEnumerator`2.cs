namespace System.Collections.Immutable;

[Nullable(0)]
[NullableContext(1)]
internal sealed class DictionaryEnumerator : IDictionaryEnumerator, IEnumerator
{
	private readonly IEnumerator<KeyValuePair`2<TKey, TValue>> _inner; //Field offset: 0x0

	public override object Current
	{
		 get { } //Length: 124
	}

	public override DictionaryEntry Entry
	{
		 get { } //Length: 320
	}

	public override object Key
	{
		 get { } //Length: 136
	}

	[Nullable(2)]
	public override object Value
	{
		[NullableContext(2)]
		 get { } //Length: 144
	}

	internal DictionaryEnumerator`2(IEnumerator<KeyValuePair`2<TKey, TValue>> inner) { }

	public override object get_Current() { }

	public override DictionaryEntry get_Entry() { }

	public override object get_Key() { }

	[NullableContext(2)]
	public override object get_Value() { }

	public override bool MoveNext() { }

	public override void Reset() { }

}

