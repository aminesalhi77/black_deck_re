namespace System.Diagnostics;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class ActivityTagsCollection : IDictionary<String, Object>, ICollection<KeyValuePair`2<String, Object>>, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable
{
	[NullableContext(0)]
	internal struct Enumerator : IEnumerator<KeyValuePair`2<String, Object>>, IEnumerator, IDisposable
	{
		private Enumerator<KeyValuePair<String, Object>> _enumerator; //Field offset: 0x0

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public override KeyValuePair<String, Object> Current
		{
			 get { } //Length: 60
		}

		[Nullable(1)]
		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 160
		}

		internal Enumerator(List<KeyValuePair`2<String, Object>> list) { }

		public override void Dispose() { }

		public override KeyValuePair<String, Object> get_Current() { }

		public override bool MoveNext() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override void System.Collections.IEnumerator.Reset() { }

	}

	private List<KeyValuePair`2<String, Object>> _list; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 72
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 8
	}

	[Nullable(2)]
	public override object Item
	{
		 get { } //Length: 132
		 set { } //Length: 472
	}

	public override ICollection<String> Keys
	{
		 get { } //Length: 540
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	public override ICollection<Object> Values
	{
		 get { } //Length: 540
	}

	public ActivityTagsCollection() { }

	public override void Add(KeyValuePair<String, Object> item) { }

	public override void Add(string key, object value) { }

	public override void Clear() { }

	public override bool Contains(KeyValuePair<String, Object> item) { }

	public override bool ContainsKey(string key) { }

	public override void CopyTo(KeyValuePair<String, Object>[] array, int arrayIndex) { }

	private int FindIndex(string key) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override object get_Item(string key) { }

	public override ICollection<String> get_Keys() { }

	public override ICollection<Object> get_Values() { }

	public Enumerator GetEnumerator() { }

	public override bool Remove(string key) { }

	public override bool Remove(KeyValuePair<String, Object> item) { }

	public override void set_Item(string key, object value) { }

	private override IEnumerator<KeyValuePair`2<String, Object>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.GetEnumerator() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetValue(string key, out object value) { }

}

