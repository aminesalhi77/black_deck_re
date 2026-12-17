using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Nodes;

[DebuggerDisplay("JsonArray[{List.Count}]")]
[DebuggerTypeProxy(typeof(DebugView))]
internal sealed class JsonArray : JsonNode, IList<JsonNode>, ICollection<JsonNode>, IEnumerable<JsonNode>, IEnumerable
{
	[ExcludeFromCodeCoverage]
	private class DebugView
	{
	}

	private JsonElement? _jsonElement;

	private List<JsonNode?>? _list;

	internal List<JsonNode?> List => null;

	public int Count => 0;

	bool ICollection<JsonNode>.IsReadOnly => false;

	internal JsonArray(JsonElement element, JsonNodeOptions? options = null)
	{
	}

	internal JsonNode? GetItem(int index)
	{
		return null;
	}

	internal void SetItem(int index, JsonNode? value)
	{
	}

	public override void WriteTo(Utf8JsonWriter writer, JsonSerializerOptions? options = null)
	{
	}

	private void CreateNodes()
	{
	}

	public void Add(JsonNode? item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(JsonNode? item)
	{
		return false;
	}

	public int IndexOf(JsonNode? item)
	{
		return 0;
	}

	public void Insert(int index, JsonNode? item)
	{
	}

	public bool Remove(JsonNode? item)
	{
		return false;
	}

	public void RemoveAt(int index)
	{
	}

	void ICollection<JsonNode>.CopyTo(JsonNode?[]? array, int index)
	{
	}

	public IEnumerator<JsonNode?>? GetEnumerator()
	{
		return null;
	}

	IEnumerator? IEnumerable.GetEnumerator()
	{
		return null;
	}

	private void DetachParent(JsonNode? item)
	{
	}
}
