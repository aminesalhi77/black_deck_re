namespace System.Text.Json.Nodes;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal abstract class JsonNode
{
	private JsonNode _parent; //Field offset: 0x10
	private Nullable<JsonNodeOptions> _options; //Field offset: 0x18

	[Nullable(2)]
	public override JsonNode Item
	{
		[NullableContext(2)]
		 get { } //Length: 32
		[NullableContext(2)]
		 set { } //Length: 48
	}

	[Nullable(2)]
	public override JsonNode Item
	{
		 get { } //Length: 64
		 set { } //Length: 48
	}

	public Nullable<JsonNodeOptions> Options
	{
		 get { } //Length: 84
	}

	[Nullable(2)]
	public internal JsonNode Parent
	{
		[NullableContext(2)]
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal JsonNode(Nullable<JsonNodeOptions> options = null) { }

	public JsonArray AsArray() { }

	public JsonObject AsObject() { }

	internal void AssignParent(JsonNode parent) { }

	[NullableContext(2)]
	public override JsonNode get_Item(int index) { }

	public override JsonNode get_Item(string propertyName) { }

	public Nullable<JsonNodeOptions> get_Options() { }

	[NullableContext(2)]
	public JsonNode get_Parent() { }

	[NullableContext(2)]
	public override void set_Item(int index, JsonNode value) { }

	public override void set_Item(string propertyName, JsonNode value) { }

	internal void set_Parent(JsonNode value) { }

	public virtual string ToString() { }

	public abstract void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions options = null) { }

}

