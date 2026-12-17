namespace System.Text.Json;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class JsonSerializer
{
	internal static readonly Byte[] s_idPropertyName; //Field offset: 0x0
	internal static readonly Byte[] s_refPropertyName; //Field offset: 0x8
	internal static readonly Byte[] s_valuesPropertyName; //Field offset: 0x10
	internal static readonly JsonEncodedText s_metadataId; //Field offset: 0x18
	internal static readonly JsonEncodedText s_metadataRef; //Field offset: 0x28
	internal static readonly JsonEncodedText s_metadataValues; //Field offset: 0x38

	private static JsonSerializer() { }

	private static Type GetRuntimeType(in TValue value) { }

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	private static JsonTypeInfo GetTypeInfo(JsonSerializerOptions options, Type runtimeType) { }

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static string Serialize(TValue value, JsonSerializerOptions options = null) { }

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static void Serialize(Utf8JsonWriter writer, TValue value, JsonSerializerOptions options = null) { }

	public static void Serialize(Utf8JsonWriter writer, TValue value, JsonTypeInfo<TValue> jsonTypeInfo) { }

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static Byte[] SerializeToUtf8Bytes(TValue value, JsonSerializerOptions options = null) { }

	internal static bool TryWriteReferenceForBoxedStruct(object currentValue, ref WriteStack state, Utf8JsonWriter writer) { }

	private static Byte[] WriteBytesUsingSerializer(in TValue value, JsonTypeInfo jsonTypeInfo) { }

	internal static MetadataPropertyName WriteReferenceForCollection(JsonConverter jsonConverter, object currentValue, ref WriteStack state, Utf8JsonWriter writer) { }

	internal static MetadataPropertyName WriteReferenceForObject(JsonConverter jsonConverter, object currentValue, ref WriteStack state, Utf8JsonWriter writer) { }

	private static string WriteStringUsingSerializer(in TValue value, JsonTypeInfo jsonTypeInfo) { }

	private static void WriteUsingGeneratedSerializer(Utf8JsonWriter writer, in TValue value, JsonTypeInfo jsonTypeInfo) { }

	private static void WriteUsingSerializer(Utf8JsonWriter writer, in TValue value, JsonTypeInfo jsonTypeInfo) { }

}

