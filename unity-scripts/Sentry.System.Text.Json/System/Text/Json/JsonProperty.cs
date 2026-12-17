using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace System.Text.Json;

[DebuggerDisplay("{DebuggerDisplay,nq}")]
internal readonly struct JsonProperty
{
	[CompilerGenerated]
	private readonly string _name__BackingField;

	public JsonElement Value { get; } = default;

	private string? _name
	{
		[CompilerGenerated]
		get
		{
			return _name__BackingField;
		}
	}

	public string Name => null;

	internal JsonProperty(JsonElement value, string name = null)
	{
		_name = null;
	}

	public override string ToString()
	{
		return null;
	}
}
