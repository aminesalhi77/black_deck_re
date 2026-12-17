using System.Collections.Concurrent;
using System.Text.Encodings.Web;

namespace System.Text.Json.Serialization.Converters;

internal sealed class EnumConverter<T> : JsonConverter<T> where T : struct, Enum
{
	private static readonly TypeCode s_enumTypeCode;

	private static readonly string s_negativeSign;

	private readonly EnumConverterOptions _converterOptions;

	private readonly JsonNamingPolicy _namingPolicy;

	private readonly ConcurrentDictionary<ulong, JsonEncodedText> _nameCache;

	private ConcurrentDictionary<ulong, JsonEncodedText> _dictionaryKeyPolicyCache;

	public override bool CanConvert(Type type)
	{
		return false;
	}

	public EnumConverter(EnumConverterOptions converterOptions, JsonSerializerOptions serializerOptions)
	{
	}

	public EnumConverter(EnumConverterOptions converterOptions, JsonNamingPolicy namingPolicy, JsonSerializerOptions serializerOptions)
	{
	}

	public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
	{
	}

	private static ulong ConvertToUInt64(object value)
	{
		return 0uL;
	}

	private static bool IsValidIdentifier(string value)
	{
		return false;
	}

	private JsonEncodedText FormatEnumValue(string value, JavaScriptEncoder encoder)
	{
		return default;
	}

	private string FormatEnumValueToString(string value, JavaScriptEncoder encoder)
	{
		return null;
	}

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty)
	{
	}
}
