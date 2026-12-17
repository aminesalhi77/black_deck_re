using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json;

internal static class JsonSerializer
{
	internal static readonly byte[] s_idPropertyName;

	internal static readonly byte[] s_refPropertyName;

	internal static readonly byte[] s_valuesPropertyName;

	internal static readonly JsonEncodedText s_metadataId;

	internal static readonly JsonEncodedText s_metadataRef;

	internal static readonly JsonEncodedText s_metadataValues;

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	private static JsonTypeInfo GetTypeInfo(JsonSerializerOptions options, Type runtimeType)
	{
		return null;
	}

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static byte[] SerializeToUtf8Bytes<TValue>(TValue value, JsonSerializerOptions? options = null) where TValue : notnull
	{
		return null;
	}

	private static byte[] WriteBytesUsingSerializer<TValue>(in TValue value, JsonTypeInfo jsonTypeInfo) where TValue : notnull
	{
		return null;
	}

	internal static MetadataPropertyName WriteReferenceForObject(JsonConverter jsonConverter, object currentValue, ref WriteStack state, Utf8JsonWriter writer)
	{
		return MetadataPropertyName.NoMetadata;
	}

	internal static MetadataPropertyName WriteReferenceForCollection(JsonConverter jsonConverter, object currentValue, ref WriteStack state, Utf8JsonWriter writer)
	{
		return MetadataPropertyName.NoMetadata;
	}

	internal static bool TryWriteReferenceForBoxedStruct(object currentValue, ref WriteStack state, Utf8JsonWriter writer)
	{
		return false;
	}

	private static void WriteUsingGeneratedSerializer<TValue>(Utf8JsonWriter writer, in TValue value, JsonTypeInfo jsonTypeInfo) where TValue : notnull
	{
	}

	private static void WriteUsingSerializer<TValue>(Utf8JsonWriter writer, in TValue value, JsonTypeInfo jsonTypeInfo) where TValue : notnull
	{
	}

	private static Type GetRuntimeType<TValue>(in TValue value) where TValue : notnull
	{
		return null;
	}

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static string Serialize<TValue>(TValue value, JsonSerializerOptions? options = null) where TValue : notnull
	{
		return null;
	}

	private static string WriteStringUsingSerializer<TValue>(in TValue value, JsonTypeInfo jsonTypeInfo) where TValue : notnull
	{
		return null;
	}

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	public static void Serialize<TValue>(Utf8JsonWriter writer, TValue value, JsonSerializerOptions? options = null) where TValue : notnull
	{
	}

	public static void Serialize<TValue>(Utf8JsonWriter writer, TValue value, JsonTypeInfo<TValue> jsonTypeInfo) where TValue : notnull
	{
	}
}
