namespace PlayFab.Json;

[DefaultMember("Item")]
[EditorBrowsable(EditorBrowsableState::Never (1))]
[GeneratedCode("simple-json", "1.0.0")]
[Nullable(0)]
[NullableContext(1)]
public class JsonObject : IDictionary<String, Object>, ICollection<KeyValuePair`2<String, Object>>, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable
{
	private const int DICTIONARY_DEFAULT_SIZE = 16; //Field offset: 0x0
	private readonly Dictionary<String, Object> _members; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 80
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public object Item
	{
		 get { } //Length: 8
	}

	public override object Item
	{
		 get { } //Length: 88
		 set { } //Length: 104
	}

	public override ICollection<String> Keys
	{
		 get { } //Length: 80
	}

	public override ICollection<Object> Values
	{
		 get { } //Length: 80
	}

	public JsonObject() { }

	public JsonObject(IEqualityComparer<String> comparer) { }

	public override void Add(string key, object value) { }

	public override void Add(KeyValuePair<String, Object> item) { }

	public override void Clear() { }

	public override bool Contains(KeyValuePair<String, Object> item) { }

	public override bool ContainsKey(string key) { }

	public override void CopyTo(KeyValuePair<String, Object>[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override object get_Item(string key) { }

	public object get_Item(int index) { }

	public override ICollection<String> get_Keys() { }

	public override ICollection<Object> get_Values() { }

	internal static object GetAtIndex(IDictionary<String, Object> obj, int index) { }

	public override IEnumerator<KeyValuePair`2<String, Object>> GetEnumerator() { }

	public override bool Remove(string key) { }

	public override bool Remove(KeyValuePair<String, Object> item) { }

	public override void set_Item(string key, object value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public virtual string ToString() { }

	public override bool TryGetValue(string key, out object value) { }

}

