using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata;

internal sealed class JsonParameterInfoValues
{
	[CompilerGenerated]
	private readonly object DefaultValue__BackingField;

	public string Name { get; set; }

	public Type ParameterType { get; set; }

	public int Position { set; }

	public bool HasDefaultValue { get; set; }

	public object? DefaultValue
	{
		[CompilerGenerated]
		get
		{
			return DefaultValue__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DefaultValue__BackingField = value;
		}
	}
}
