namespace System.Text.Json;

[DefaultMember("Item")]
internal class JsonPropertyDictionary
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__18 : IEnumerator<KeyValuePair`2<String, T>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x0
		private KeyValuePair<String, T> <>2__current; //Field offset: 0x0
		public JsonPropertyDictionary<T> <>4__this; //Field offset: 0x0
		private Enumerator<KeyValuePair<String, T>> <>7__wrap1; //Field offset: 0x0

		private override KeyValuePair<String, T> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,T>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 12
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 48
		}

		[DebuggerHidden]
		public <GetEnumerator>d__18(int <>1__state) { }

		private void <>m__Finally1() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override KeyValuePair<String, T> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,T>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private sealed class KeyCollection : ICollection<String>, IEnumerable<String>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__11 : IEnumerator<String>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private string <>2__current; //Field offset: 0x0
			public KeyCollection<T> <>4__this; //Field offset: 0x0
			private IEnumerator<KeyValuePair`2<String, T>> <>7__wrap1; //Field offset: 0x0

			private override string System.Collections.Generic.IEnumerator<System.String>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 8
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 8
			}

			[DebuggerHidden]
			public <GetEnumerator>d__11(int <>1__state) { }

			private void <>m__Finally1() { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		[CompilerGenerated]
		private sealed class <System-Collections-IEnumerable-GetEnumerator>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private object <>2__current; //Field offset: 0x0
			public KeyCollection<T> <>4__this; //Field offset: 0x0
			private IEnumerator<KeyValuePair`2<String, T>> <>7__wrap1; //Field offset: 0x0

			private override object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 8
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 8
			}

			[DebuggerHidden]
			public <System-Collections-IEnumerable-GetEnumerator>d__6(int <>1__state) { }

			private void <>m__Finally1() { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		private readonly JsonPropertyDictionary<T> _parent; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 36
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public KeyCollection(JsonPropertyDictionary<T> jsonObject) { }

		public override void Add(string propertyName) { }

		public override void Clear() { }

		public override bool Contains(string propertyName) { }

		public override void CopyTo(String[] propertyNameArray, int index) { }

		public override int get_Count() { }

		public override bool get_IsReadOnly() { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__11))]
		public override IEnumerator<String> GetEnumerator() { }

		private override bool System.Collections.Generic.ICollection<System.String>.Remove(string propertyName) { }

		[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__6))]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private sealed class ValueCollection : ICollection<T>, IEnumerable<T>, IEnumerable
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__11 : IEnumerator<T>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private T <>2__current; //Field offset: 0x0
			public ValueCollection<T> <>4__this; //Field offset: 0x0
			private IEnumerator<KeyValuePair`2<String, T>> <>7__wrap1; //Field offset: 0x0

			private override T System.Collections.Generic.IEnumerator<T>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 8
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 8
			}

			[DebuggerHidden]
			public <GetEnumerator>d__11(int <>1__state) { }

			private void <>m__Finally1() { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override T System.Collections.Generic.IEnumerator<T>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		[CompilerGenerated]
		private sealed class <System-Collections-IEnumerable-GetEnumerator>d__6 : IEnumerator<Object>, IEnumerator, IDisposable
		{
			private int <>1__state; //Field offset: 0x0
			private object <>2__current; //Field offset: 0x0
			public ValueCollection<T> <>4__this; //Field offset: 0x0
			private IEnumerator<KeyValuePair`2<String, T>> <>7__wrap1; //Field offset: 0x0

			private override object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[DebuggerHidden]
				private get { } //Length: 8
			}

			private override object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				private get { } //Length: 8
			}

			[DebuggerHidden]
			public <System-Collections-IEnumerable-GetEnumerator>d__6(int <>1__state) { }

			private void <>m__Finally1() { }

			private override bool MoveNext() { }

			[DebuggerHidden]
			private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

			[DebuggerHidden]
			private override object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private override void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private override void System.IDisposable.Dispose() { }

		}

		private readonly JsonPropertyDictionary<T> _parent; //Field offset: 0x0

		public override int Count
		{
			 get { } //Length: 36
		}

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public ValueCollection(JsonPropertyDictionary<T> jsonObject) { }

		public override void Add(T jsonNode) { }

		public override void Clear() { }

		public override bool Contains(T jsonNode) { }

		public override void CopyTo(T[] nodeArray, int index) { }

		public override int get_Count() { }

		public override bool get_IsReadOnly() { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__11))]
		public override IEnumerator<T> GetEnumerator() { }

		private override bool System.Collections.Generic.ICollection<T>.Remove(T node) { }

		[IteratorStateMachine(typeof(<System-Collections-IEnumerable-GetEnumerator>d__6))]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private Dictionary<String, T> _propertyDictionary; //Field offset: 0x0
	private readonly List<KeyValuePair`2<String, T>> _propertyList; //Field offset: 0x0
	private StringComparer _stringComparer; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsReadOnly>k__BackingField; //Field offset: 0x0
	private KeyCollection<T> _keyCollection; //Field offset: 0x0
	private ValueCollection<T> _valueCollection; //Field offset: 0x0

	public int Count
	{
		 get { } //Length: 28
	}

	public bool IsReadOnly
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public T Item
	{
		 get { } //Length: 60
		 set { } //Length: 20
	}

	public ICollection<String> Keys
	{
		 get { } //Length: 16
	}

	public List<KeyValuePair`2<String, T>> List
	{
		 get { } //Length: 8
	}

	public ICollection<T> Values
	{
		 get { } //Length: 16
	}

	public JsonPropertyDictionary`1(bool caseInsensitive) { }

	public JsonPropertyDictionary`1(bool caseInsensitive, int capacity) { }

	public void Add(string propertyName, T value) { }

	public void Add(KeyValuePair<String, T> property) { }

	private void AddValue(string propertyName, T value) { }

	public void Clear() { }

	public bool Contains(KeyValuePair<String, T> item) { }

	public bool ContainsKey(string propertyName) { }

	private bool ContainsProperty(string propertyName) { }

	private bool ContainsValue(T value) { }

	public void CopyTo(KeyValuePair<String, T>[] array, int index) { }

	private void CreateDictionaryIfThresholdMet() { }

	private int FindValueIndex(string propertyName) { }

	public int get_Count() { }

	[CompilerGenerated]
	public bool get_IsReadOnly() { }

	public T get_Item(string propertyName) { }

	public ICollection<String> get_Keys() { }

	public List<KeyValuePair`2<String, T>> get_List() { }

	public ICollection<T> get_Values() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__18))]
	public IEnumerator<KeyValuePair`2<String, T>> GetEnumerator() { }

	public ICollection<String> GetKeyCollection() { }

	public ICollection<T> GetValueCollection() { }

	public void set_Item(string propertyName, T value) { }

	public T SetValue(string propertyName, T value, Action assignParent = null) { }

	public bool TryAdd(string propertyName, T value) { }

	private bool TryAddValue(string propertyName, T value) { }

	public bool TryGetPropertyValue(string propertyName, out T value) { }

	public bool TryGetValue(string propertyName, out T value) { }

	public bool TryRemoveProperty(string propertyName, out T existing) { }

}

