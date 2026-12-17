using System.Collections.Generic;

namespace Newtonsoft.Json.Linq;

public class JConstructor : JContainer
{
	private string? _name;

	private readonly List<JToken> _values;

	protected override IList<JToken> ChildrenTokens => null;

	public string? Name => null;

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

	internal override int IndexOfItem(JToken? item)
	{
		return 0;
	}

	internal JConstructor(JConstructor other, JsonCloneSettings? settings)
	{
	}

	public JConstructor(string name)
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

	public override void WriteTo(JsonWriter writer, params JsonConverter[] converters)
	{
	}

	public new static JConstructor Load(JsonReader reader, JsonLoadSettings? settings)
	{
		return null;
	}
}
