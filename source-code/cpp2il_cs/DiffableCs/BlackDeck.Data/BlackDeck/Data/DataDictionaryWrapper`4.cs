namespace BlackDeck.Data;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public sealed class DataDictionaryWrapper : IDictionary<TKey, TValue>, ICollection<KeyValuePair`2<TKey, TValue>>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IDataWrapper
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__2 : IEnumerator<KeyValuePair`2<TKey, TValue>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private KeyValuePair<TKey, TValue> <>2__current; //Field offset: 0x0
		[Nullable(0)]
		public DataDictionaryWrapper<TKeySource, TValueSource, TKey, TValue> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		private IEnumerator<KeyValuePair`2<TKeySource, TValueSource>> <>7__wrap1; //Field offset: 0x0

		private override KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 40
		}

		[DebuggerHidden]
		public <GetEnumerator>d__2(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly IDictionary<TKeySource, TValueSource> _source; //Field offset: 0x0
	private readonly List<TKey> _keysCache; //Field offset: 0x0
	private readonly List<TValue> _valuesCache; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 136
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 140
	}

	public override TValue Item
	{
		 get { } //Length: 272
		 set { } //Length: 284
	}

	public override ICollection<TKey> Keys
	{
		 get { } //Length: 1056
	}

	public override ICollection<TValue> Values
	{
		 get { } //Length: 1060
	}

	public DataDictionaryWrapper`4(IDictionary<TKeySource, TValueSource> source) { }

	public override void Add(TKey key, TValue value) { }

	public override void Add(KeyValuePair<TKey, TValue> item) { }

	public override void Clear() { }

	public override bool Contains(KeyValuePair<TKey, TValue> item) { }

	public override bool ContainsKey(TKey key) { }

	public override void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override TValue get_Item(TKey key) { }

	public override ICollection<TKey> get_Keys() { }

	public override ICollection<TValue> get_Values() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__2))]
	public override IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

	public override bool Remove(TKey key) { }

	public override bool Remove(KeyValuePair<TKey, TValue> item) { }

	public override void set_Item(TKey key, TValue value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetValue(TKey key, out TValue value) { }

}

