using System.Collections;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq;

public class JArray : JContainer, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable
{
	private readonly List<JToken> _values;

	protected override IList<JToken> ChildrenTokens => null;

	public override JTokenType Type => JTokenType.None;

	public override JToken? this[object key]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public JToken this[int index]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IsReadOnly => false;

	public JArray()
	{
	}

	internal JArray(JArray other, JsonCloneSettings? settings)
	{
	}

	public JArray(params object[] content)
	{
	}

	public JArray(object content)
	{
	}

	internal override bool DeepEquals(JToken node)
	{
		return false;
	}

	internal override JToken CloneToken(JsonCloneSettings? settings = null)
	{
		return null;
	}

	public static JArray Load(JsonReader reader)
	{
		return null;
	}

	public new static JArray Load(JsonReader reader, JsonLoadSettings? settings)
	{
		return null;
	}

	public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
	{
	}

	internal override int IndexOfItem(JToken? item)
	{
		return 0;
	}

	public int IndexOf(JToken item)
	{
		return 0;
	}

	public void Insert(int index, JToken item)
	{
	}

	public void RemoveAt(int index)
	{
	}

	public IEnumerator<JToken> GetEnumerator()
	{
		return null;
	}

	public void Add(JToken item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(JToken item)
	{
		return false;
	}

	public void CopyTo(JToken[] array, int arrayIndex)
	{
	}

	public bool Remove(JToken item)
	{
		return false;
	}
}
