using System.Collections;
using System.Collections.Generic;

namespace System.Text.Json.Serialization;

internal sealed class ConverterList : IList<JsonConverter>, ICollection<JsonConverter>, IEnumerable<JsonConverter>, IEnumerable
{
	private readonly List<JsonConverter> _list;

	private readonly JsonSerializerOptions _options;

	public JsonConverter this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int Count => 0;

	public bool IsReadOnly => false;

	public ConverterList(JsonSerializerOptions options)
	{
	}

	public void Add(JsonConverter item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(JsonConverter item)
	{
		return false;
	}

	public void CopyTo(JsonConverter[] array, int arrayIndex)
	{
	}

	public IEnumerator<JsonConverter> GetEnumerator()
	{
		return null;
	}

	public int IndexOf(JsonConverter item)
	{
		return 0;
	}

	public void Insert(int index, JsonConverter item)
	{
	}

	public bool Remove(JsonConverter item)
	{
		return false;
	}

	public void RemoveAt(int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
