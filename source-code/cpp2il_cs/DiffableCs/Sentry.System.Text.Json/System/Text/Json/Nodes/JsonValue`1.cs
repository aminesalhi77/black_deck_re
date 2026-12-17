namespace System.Text.Json.Nodes;

[DebuggerDisplay("{ToJsonString(),nq}")]
[DebuggerTypeProxy(typeof(DebugView))]
internal abstract class JsonValue : JsonValue
{
	[DebuggerDisplay("{Json,nq}")]
	[ExcludeFromCodeCoverage]
	private class DebugView
	{

	}

	public readonly TValue _value; //Field offset: 0x0

	public TValue Value
	{
		 get { } //Length: 12
	}

	public JsonValue`1(TValue value, Nullable<JsonNodeOptions> options = null) { }

	public TValue get_Value() { }

}

