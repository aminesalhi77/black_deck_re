namespace System.Text.Json.Serialization.Converters;

internal sealed class EnumConverter : JsonConverter<T>
{
	private static readonly TypeCode s_enumTypeCode; //Field offset: 0x0
	private static readonly string s_negativeSign; //Field offset: 0x0
	private readonly EnumConverterOptions _converterOptions; //Field offset: 0x0
	private readonly JsonNamingPolicy _namingPolicy; //Field offset: 0x0
	private readonly ConcurrentDictionary<UInt64, JsonEncodedText> _nameCache; //Field offset: 0x0
	private ConcurrentDictionary<UInt64, JsonEncodedText> _dictionaryKeyPolicyCache; //Field offset: 0x0

	private static EnumConverter`1() { }

	public EnumConverter`1(EnumConverterOptions converterOptions, JsonSerializerOptions serializerOptions) { }

	public EnumConverter`1(EnumConverterOptions converterOptions, JsonNamingPolicy namingPolicy, JsonSerializerOptions serializerOptions) { }

	public virtual bool CanConvert(Type type) { }

	private static ulong ConvertToUInt64(object value) { }

	private JsonEncodedText FormatEnumValue(string value, JavaScriptEncoder encoder) { }

	private string FormatEnumValueToString(string value, JavaScriptEncoder encoder) { }

	private static bool IsValidIdentifier(string value) { }

	public virtual void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

	internal virtual void WriteAsPropertyNameCore(Utf8JsonWriter writer, T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

}

