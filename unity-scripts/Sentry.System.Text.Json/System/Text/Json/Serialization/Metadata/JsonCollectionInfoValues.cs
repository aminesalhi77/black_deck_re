using System.Runtime.CompilerServices;

namespace System.Text.Json.Serialization.Metadata;

internal sealed class JsonCollectionInfoValues<TCollection>
{
	[CompilerGenerated]
	private readonly Func<TCollection?>? ObjectCreator__BackingField;

	[CompilerGenerated]
	private readonly JsonTypeInfo? ElementInfo__BackingField;

	[CompilerGenerated]
	private readonly Action<Utf8JsonWriter?, TCollection?>? SerializeHandler__BackingField;

	public Func<TCollection>? ObjectCreator
	{
		[CompilerGenerated]
		get
		{
			return ObjectCreator__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ObjectCreator__BackingField = value;
		}
	}

	public JsonTypeInfo? KeyInfo { get; set; }

	public JsonTypeInfo ElementInfo
	{
		[CompilerGenerated]
		get
		{
			return ElementInfo__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ElementInfo__BackingField = value;
		}
	}

	public JsonNumberHandling NumberHandling { get; set; }

	public Action<Utf8JsonWriter, TCollection>? SerializeHandler
	{
		[CompilerGenerated]
		get
		{
			return SerializeHandler__BackingField;
		}
		[CompilerGenerated]
		set
		{
			SerializeHandler__BackingField = value;
		}
	}
}
