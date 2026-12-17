namespace BlackDeck.Data;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public sealed class DataDictionaryWrapperRead : IReadOnlyDictionary<TKey, TValue>, IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TKey, TValue>>, IDataWrapper
{
	[CompilerGenerated]
	private sealed class <get_Keys>d__11 : IEnumerable<TKey>, IEnumerable, IEnumerator<TKey>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TKey <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		[Nullable(0)]
		public DataDictionaryWrapperRead<TKeySource, TValueSource, TKey, TValue> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<TKeySource> <>7__wrap1; //Field offset: 0x0

		private override TKey System.Collections.Generic.IEnumerator<TKey>.Current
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
		public <get_Keys>d__11(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TKey> System.Collections.Generic.IEnumerable<TKey>.GetEnumerator() { }

		[DebuggerHidden]
		private override TKey System.Collections.Generic.IEnumerator<TKey>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <get_Values>d__13 : IEnumerable<TValue>, IEnumerable, IEnumerator<TValue>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private TValue <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		[Nullable(0)]
		public DataDictionaryWrapperRead<TKeySource, TValueSource, TKey, TValue> <>4__this; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<TValueSource> <>7__wrap1; //Field offset: 0x0

		private override TValue System.Collections.Generic.IEnumerator<TValue>.Current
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
		public <get_Values>d__13(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator() { }

		[DebuggerHidden]
		private override TValue System.Collections.Generic.IEnumerator<TValue>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__2 : IEnumerator<KeyValuePair`2<TKey, TValue>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private KeyValuePair<TKey, TValue> <>2__current; //Field offset: 0x0
		[Nullable(0)]
		public DataDictionaryWrapperRead<TKeySource, TValueSource, TKey, TValue> <>4__this; //Field offset: 0x0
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

	private readonly IReadOnlyDictionary<TKeySource, TValueSource> _source; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 136
	}

	public override TValue Item
	{
		 get { } //Length: 320
	}

	public override IEnumerable<TKey> Keys
	{
		[IteratorStateMachine(typeof(<get_Keys>d__11))]
		 get { } //Length: 120
	}

	public override IEnumerable<TValue> Values
	{
		[IteratorStateMachine(typeof(<get_Values>d__13))]
		 get { } //Length: 120
	}

	public DataDictionaryWrapperRead`4(IReadOnlyDictionary<TKeySource, TValueSource> source) { }

	public override bool ContainsKey(TKey key) { }

	public override int get_Count() { }

	public override TValue get_Item(TKey key) { }

	[IteratorStateMachine(typeof(<get_Keys>d__11))]
	public override IEnumerable<TKey> get_Keys() { }

	[IteratorStateMachine(typeof(<get_Values>d__13))]
	public override IEnumerable<TValue> get_Values() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__2))]
	public override IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetValue(TKey key, out TValue value) { }

}

