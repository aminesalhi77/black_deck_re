namespace System.Text.Json.Serialization.Metadata;

internal abstract class JsonParameterInfo
{
	public JsonParameterInfoValues ClrInfo;

	private JsonConverter ConverterBase { set; }

	private bool MatchingPropertyCanBeNull { set; }

	private protected object DefaultValue { set; }

	private bool IgnoreDefaultValuesOnRead { set; }

	public JsonSerializerOptions Options { set; }

	private byte[] NameAsUtf8Bytes { set; }

	private JsonNumberHandling? NumberHandling { set; }

	public Type RuntimePropertyType { set; }

	private bool ShouldDeserialize { set; }

	public virtual void Initialize(JsonParameterInfoValues parameterInfo, JsonPropertyInfo matchingProperty, JsonSerializerOptions options)
	{
	}

	public static JsonParameterInfo CreateIgnoredParameterPlaceholder(JsonParameterInfoValues parameterInfo, JsonPropertyInfo matchingProperty, bool sourceGenMode)
	{
		return null;
	}
}
internal sealed class JsonParameterInfo<T> : JsonParameterInfo
{
	public T TypedDefaultValue { get; private set; }

	public override void Initialize(JsonParameterInfoValues parameterInfo, JsonPropertyInfo matchingProperty, JsonSerializerOptions options)
	{
	}

	private void InitializeDefaultValue(JsonPropertyInfo matchingProperty)
	{
	}
}
