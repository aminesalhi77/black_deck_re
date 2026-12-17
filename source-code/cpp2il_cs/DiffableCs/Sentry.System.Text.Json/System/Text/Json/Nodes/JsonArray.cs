namespace System.Text.Json.Nodes;

[DebuggerDisplay("JsonArray[{List.Count}]")]
[DebuggerTypeProxy(typeof(DebugView))]
[Nullable(0)]
[NullableContext(2)]
internal sealed class JsonArray : JsonNode, IList<JsonNode>, ICollection<JsonNode>, IEnumerable<JsonNode>, IEnumerable
{
	[ExcludeFromCodeCoverage]
	private class DebugView
	{

	}

	private Nullable<JsonElement> _jsonElement; //Field offset: 0x20
	private List<JsonNode> _list; //Field offset: 0x38

	public override int Count
	{
		 get { } //Length: 80
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	internal List<JsonNode> List
	{
		internal get { } //Length: 24
	}

	private override bool System.Collections.Generic.ICollection<System.Text.Json.Nodes.JsonNode>.IsReadOnly
	{
		private get { } //Length: 8
	}

	internal JsonArray(JsonElement element, Nullable<JsonNodeOptions> options = null) { }

	public override void Add(JsonNode item) { }

	public override void Clear() { }

	public override bool Contains(JsonNode item) { }

	private void CreateNodes() { }

	private void DetachParent(JsonNode item) { }

	public override int get_Count() { }

	internal List<JsonNode> get_List() { }

	public override IEnumerator<JsonNode> GetEnumerator() { }

	internal JsonNode GetItem(int index) { }

	public override int IndexOf(JsonNode item) { }

	public override void Insert(int index, JsonNode item) { }

	public override bool Remove(JsonNode item) { }

	public override void RemoveAt(int index) { }

	internal void SetItem(int index, JsonNode value) { }

	private override void System.Collections.Generic.ICollection<System.Text.Json.Nodes.JsonNode>.CopyTo(JsonNode[] array, int index) { }

	private override bool System.Collections.Generic.ICollection<System.Text.Json.Nodes.JsonNode>.get_IsReadOnly() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[NullableContext(1)]
	public virtual void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

