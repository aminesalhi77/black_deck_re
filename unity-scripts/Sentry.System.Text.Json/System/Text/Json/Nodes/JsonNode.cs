namespace System.Text.Json.Nodes;

internal abstract class JsonNode
{
	private JsonNode _parent;

	private JsonNodeOptions? _options;

	public JsonNodeOptions? Options => null;

	public JsonNode? Parent
	{
		get
		{
			return null;
		}
		internal set
		{
		}
	}

	public JsonNode? this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public JsonNode? this[string propertyName]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal JsonNode(JsonNodeOptions? options = null)
	{
	}

	public JsonArray AsArray()
	{
		return null;
	}

	public JsonObject AsObject()
	{
		return null;
	}

	internal void AssignParent(JsonNode parent)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public abstract void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions? options = null);
}
