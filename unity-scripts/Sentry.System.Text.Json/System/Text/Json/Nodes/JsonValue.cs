using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Nodes;

internal abstract class JsonValue : JsonNode
{
	private protected JsonValue(JsonNodeOptions? options = null)
	{
	}
}
[DebuggerTypeProxy(typeof(JsonValue<>.DebugView))]
[DebuggerDisplay("{ToJsonString(),nq}")]
internal abstract class JsonValue<TValue> : JsonValue
{
	[DebuggerDisplay("{Json,nq}")]
	[ExcludeFromCodeCoverage]
	private class DebugView
	{
	}

	public readonly TValue _value;

	public TValue Value => default;

	public JsonValue(TValue value, JsonNodeOptions? options = null)
	{
	}
}
