namespace Sentry.Internal.Extensions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class JsonExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal JsonSerializerContext <.cctor>b__6_0(JsonSerializerOptions options) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass40_0
	{
		[Nullable(0)]
		public object value; //Field offset: 0x0

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass41_0
	{
		public bool preserveReferences; //Field offset: 0x0
		[Nullable(0)]
		public Utf8JsonWriter writer; //Field offset: 0x8
		[Nullable(0)]
		public object value; //Field offset: 0x10

	}

	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(0)]
		public static Func<JsonElement, Object> <0>__GetDynamicOrNull; //Field offset: 0x0

	}

	private static readonly JsonConverter[] DefaultConverters; //Field offset: 0x0
	private static List<JsonConverter> CustomConverters; //Field offset: 0x8
	[CompilerGenerated]
	private static bool <JsonPreserveReferences>k__BackingField; //Field offset: 0x10
	private static JsonSerializerOptions SerializerOptions; //Field offset: 0x18
	private static JsonSerializerOptions AltSerializerOptions; //Field offset: 0x20
	private static List<JsonSerializerContext> DefaultSerializerContexts; //Field offset: 0x28
	private static List<JsonSerializerContext> ReferencePreservingSerializerContexts; //Field offset: 0x30
	private static List<Func`2<JsonSerializerOptions, JsonSerializerContext>> JsonSerializerContextBuilders; //Field offset: 0x38

	internal static bool JsonPreserveReferences
	{
		[CompilerGenerated]
		internal get { } //Length: 88
	}

	private static JsonExtensions() { }

	[CompilerGenerated]
	[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
	[UnconditionalSuppressMessage("AOT", "IL3050: RequiresDynamicCode", Justification = "Non-trimmable code is avoided at runtime")]
	internal static void <InternalSerialize>g__JitSerialize|41_0(ref <>c__DisplayClass41_0 unnamed_param_0) { }

	[CompilerGenerated]
	[UnconditionalSuppressMessage("AOT", "IL3050: RequiresDynamicCode", Justification = "Non-trimmable code is avoided at runtime")]
	[UnconditionalSuppressMessage("Trimming", "IL2026: RequiresUnreferencedCode", Justification = "Non-trimmable code is avoided at runtime")]
	internal static Byte[] <InternalSerializeToUtf8Bytes>g__JitSerializeToUtf8Bytes|40_0(ref <>c__DisplayClass40_0 unnamed_param_0) { }

	private static JsonSerializerOptions BuildOptions(bool preserveReferences) { }

	[Extension]
	public static void Deconstruct(JsonProperty jsonProperty, out string name, out JsonElement value) { }

	[CompilerGenerated]
	internal static bool get_JsonPreserveReferences() { }

	[Extension]
	[NullableContext(0)]
	public static Dictionary<String, TValue> GetDictionaryOrNull(JsonElement json, Func<JsonElement, TValue> factory) { }

	[Extension]
	public static Dictionary<String, Object> GetDictionaryOrNull(JsonElement json) { }

	[Extension]
	[NullableContext(2)]
	public static object GetDynamicOrNull(JsonElement json) { }

	[Extension]
	public static Nullable<Int64> GetHexAsLong(JsonElement json) { }

	[Extension]
	[NullableContext(2)]
	private static object GetNumber(JsonElement json) { }

	[Extension]
	public static Nullable<JsonElement> GetPropertyOrNull(JsonElement json, string name) { }

	[Extension]
	public static Dictionary<String, String> GetStringDictionaryOrNull(JsonElement json) { }

	[Extension]
	public static string GetStringOrThrow(JsonElement json) { }

	private static void InternalSerialize(Utf8JsonWriter writer, object value, bool preserveReferences = false) { }

	private static Byte[] InternalSerializeToUtf8Bytes(object value) { }

	internal static void ResetSerializerOptions() { }

	[Extension]
	public static void WriteArray(Utf8JsonWriter writer, string propertyName, IEnumerable<T> arr, IDiagnosticLogger logger) { }

	[Extension]
	public static void WriteArrayIfNotEmpty(Utf8JsonWriter writer, string propertyName, IEnumerable<T> arr, IDiagnosticLogger logger) { }

	[Extension]
	[NullableContext(2)]
	public static void WriteArrayValue(Utf8JsonWriter writer, IEnumerable<T> arr, IDiagnosticLogger logger) { }

	[Extension]
	public static void WriteBooleanIfNotNull(Utf8JsonWriter writer, string propertyName, Nullable<Boolean> value) { }

	[Extension]
	public static void WriteBooleanIfTrue(Utf8JsonWriter writer, string propertyName, Nullable<Boolean> value) { }

	[Extension]
	public static void WriteDictionary(Utf8JsonWriter writer, string propertyName, IEnumerable<KeyValuePair`2<String, Object>> dic, IDiagnosticLogger logger) { }

	[Extension]
	public static void WriteDictionary(Utf8JsonWriter writer, string propertyName, IEnumerable<KeyValuePair`2<String, TValue>> dic, IDiagnosticLogger logger) { }

	[Extension]
	public static void WriteDictionaryIfNotEmpty(Utf8JsonWriter writer, string propertyName, IEnumerable<KeyValuePair`2<String, Object>> dic, IDiagnosticLogger logger) { }

	[Extension]
	public static void WriteDictionaryIfNotEmpty(Utf8JsonWriter writer, string propertyName, IEnumerable<KeyValuePair`2<String, TValue>> dic, IDiagnosticLogger logger) { }

	[Extension]
	[NullableContext(2)]
	public static void WriteDictionaryValue(Utf8JsonWriter writer, IEnumerable<KeyValuePair`2<String, TValue>> dic, IDiagnosticLogger logger, bool includeNullValues = true) { }

	[Extension]
	public static void WriteDictionaryValue(Utf8JsonWriter writer, IEnumerable<KeyValuePair`2<String, Object>> dic, IDiagnosticLogger logger, bool includeNullValues = true) { }

	[Extension]
	public static void WriteDynamic(Utf8JsonWriter writer, string propertyName, object value, IDiagnosticLogger logger) { }

	[Extension]
	public static void WriteDynamicIfNotNull(Utf8JsonWriter writer, string propertyName, object value, IDiagnosticLogger logger) { }

	[Extension]
	[NullableContext(2)]
	public static void WriteDynamicValue(Utf8JsonWriter writer, object value, IDiagnosticLogger logger) { }

	[Extension]
	public static void WriteNumberIfNotNull(Utf8JsonWriter writer, string propertyName, Nullable<Single> value) { }

	[Extension]
	public static void WriteNumberIfNotNull(Utf8JsonWriter writer, string propertyName, Nullable<Int64> value) { }

	[Extension]
	public static void WriteNumberIfNotNull(Utf8JsonWriter writer, string propertyName, Nullable<Int16> value) { }

	[Extension]
	public static void WriteNumberIfNotNull(Utf8JsonWriter writer, string propertyName, Nullable<Int32> value) { }

	[Extension]
	public static void WriteSerializable(Utf8JsonWriter writer, string propertyName, ISentryJsonSerializable value, IDiagnosticLogger logger) { }

	[Extension]
	public static void WriteSerializableIfNotNull(Utf8JsonWriter writer, string propertyName, ISentryJsonSerializable value, IDiagnosticLogger logger) { }

	[Extension]
	public static void WriteSerializableValue(Utf8JsonWriter writer, ISentryJsonSerializable value, IDiagnosticLogger logger) { }

	[Extension]
	public static void WriteString(Utf8JsonWriter writer, string propertyName, IEnumeration value) { }

	[Extension]
	public static void WriteStringArray(Utf8JsonWriter writer, string propertyName, IEnumerable<String> arr) { }

	[Extension]
	public static void WriteStringArrayIfNotEmpty(Utf8JsonWriter writer, string propertyName, IEnumerable<String> arr) { }

	[Extension]
	public static void WriteStringArrayValue(Utf8JsonWriter writer, IEnumerable<String> arr) { }

	[Extension]
	public static void WriteStringDictionary(Utf8JsonWriter writer, string propertyName, IEnumerable<KeyValuePair`2<String, String>> dic) { }

	[Extension]
	public static void WriteStringDictionaryIfNotEmpty(Utf8JsonWriter writer, string propertyName, IEnumerable<KeyValuePair`2<String, String>> dic) { }

	[Extension]
	public static void WriteStringDictionaryValue(Utf8JsonWriter writer, IEnumerable<KeyValuePair`2<String, String>> dic) { }

	[Extension]
	public static void WriteStringIfNotNull(Utf8JsonWriter writer, string propertyName, Nullable<DateTimeOffset> value) { }

	[Extension]
	public static void WriteStringIfNotWhiteSpace(Utf8JsonWriter writer, string propertyName, string value) { }

}

