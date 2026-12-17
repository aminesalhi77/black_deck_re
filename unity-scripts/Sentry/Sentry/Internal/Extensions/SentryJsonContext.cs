using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Sentry.Internal.Extensions;

[JsonSerializable(typeof(GrowableArray<int>))]
[JsonSerializable(typeof(Dictionary<string, bool>))]
[JsonSerializable(typeof(Dictionary<string, object>))]
[GeneratedCode("System.Text.Json.SourceGeneration", "6.0.10.45918")]
internal class SentryJsonContext : JsonSerializerContext
{
	private JsonTypeInfo<int>? _Int32;

	private JsonTypeInfo<GrowableArray<int>>? _GrowableArrayInt32;

	private JsonTypeInfo<string>? _String;

	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<Dictionary<string, bool>>? _DictionaryStringBoolean;

	private JsonTypeInfo<object>? _Object;

	private JsonTypeInfo<Dictionary<string, object>>? _DictionaryStringObject;

	public JsonTypeInfo<int> Int32 => null;

	public JsonTypeInfo<GrowableArray<int>> GrowableArrayInt32 => null;

	public JsonTypeInfo<string> String => null;

	public JsonTypeInfo<bool> Boolean => null;

	public JsonTypeInfo<Dictionary<string, bool>> DictionaryStringBoolean => null;

	public JsonTypeInfo<object> Object => null;

	public JsonTypeInfo<Dictionary<string, object>> DictionaryStringObject => null;

	private static JsonSerializerOptions s_defaultOptions { get; }

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; }

	private static void GrowableArrayInt32SerializeHandler(Utf8JsonWriter writer, GrowableArray<int> value)
	{
	}

	private static void DictionaryStringBooleanSerializeHandler(Utf8JsonWriter writer, Dictionary<string, bool>? value)
	{
	}

	public SentryJsonContext(JsonSerializerOptions options)
	{
	}

	private JsonConverter GetRuntimeProvidedCustomConverter(Type type)
	{
		return null;
	}

	public override JsonTypeInfo GetTypeInfo(Type type)
	{
		return null;
	}
}
