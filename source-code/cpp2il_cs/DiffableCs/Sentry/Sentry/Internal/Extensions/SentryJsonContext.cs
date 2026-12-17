namespace Sentry.Internal.Extensions;

[GeneratedCode("System.Text.Json.SourceGeneration", "6.0.10.45918")]
[JsonSerializable(typeof(Sentry.Internal.GrowableArray`1<System.Int32>))]
[JsonSerializable(typeof(System.Collections.Generic.Dictionary`2<System.String, System.Boolean>))]
[JsonSerializable(typeof(System.Collections.Generic.Dictionary`2<System.String, System.Object>))]
[Nullable(0)]
[NullableContext(1)]
internal class SentryJsonContext : JsonSerializerContext
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<GrowableArray`1<Int32>> <>9__5_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<Dictionary`2<String, Boolean>> <>9__15_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Dictionary`2<String, Object>> <>9__22_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal Dictionary<String, Boolean> <get_DictionaryStringBoolean>b__15_0() { }

		internal Dictionary<String, Object> <get_DictionaryStringObject>b__22_0() { }

		[NullableContext(0)]
		internal GrowableArray<Int32> <get_GrowableArrayInt32>b__5_0() { }

	}

	[CompilerGenerated]
	private static class <>O
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Utf8JsonWriter, GrowableArray`1<Int32>> <0>__GrowableArrayInt32SerializeHandler; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Action<Utf8JsonWriter, Dictionary`2<String, Boolean>> <1>__DictionaryStringBooleanSerializeHandler; //Field offset: 0x8

	}

	[CompilerGenerated]
	private static readonly JsonSerializerOptions <s_defaultOptions>k__BackingField; //Field offset: 0x0
	[Nullable(2)]
	private JsonTypeInfo<Int32> _Int32; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {2, 0})]
	private JsonTypeInfo<GrowableArray`1<Int32>> _GrowableArrayInt32; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<String> _String; //Field offset: 0x30
	[Nullable(2)]
	private JsonTypeInfo<Boolean> _Boolean; //Field offset: 0x38
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	private JsonTypeInfo<Dictionary`2<String, Boolean>> _DictionaryStringBoolean; //Field offset: 0x40
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<Object> _Object; //Field offset: 0x48
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1, 1})]
	private JsonTypeInfo<Dictionary`2<String, Object>> _DictionaryStringObject; //Field offset: 0x50
	[CompilerGenerated]
	[Nullable(2)]
	private readonly JsonSerializerOptions <GeneratedSerializerOptions>k__BackingField; //Field offset: 0x58

	public JsonTypeInfo<Boolean> Boolean
	{
		 get { } //Length: 400
	}

	public JsonTypeInfo<Dictionary`2<String, Boolean>> DictionaryStringBoolean
	{
		 get { } //Length: 920
	}

	public JsonTypeInfo<Dictionary`2<String, Object>> DictionaryStringObject
	{
		 get { } //Length: 792
	}

	[Nullable(2)]
	protected virtual JsonSerializerOptions GeneratedSerializerOptions
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	public JsonTypeInfo<GrowableArray`1<Int32>> GrowableArrayInt32
	{
		 get { } //Length: 920
	}

	public JsonTypeInfo<Int32> Int32
	{
		 get { } //Length: 400
	}

	public JsonTypeInfo<Object> Object
	{
		 get { } //Length: 400
	}

	private static JsonSerializerOptions s_defaultOptions
	{
		[CompilerGenerated]
		private get { } //Length: 88
	}

	public JsonTypeInfo<String> String
	{
		 get { } //Length: 400
	}

	private static SentryJsonContext() { }

	public SentryJsonContext(JsonSerializerOptions options) { }

	private static void DictionaryStringBooleanSerializeHandler(Utf8JsonWriter writer, Dictionary<String, Boolean> value) { }

	public JsonTypeInfo<Boolean> get_Boolean() { }

	public JsonTypeInfo<Dictionary`2<String, Boolean>> get_DictionaryStringBoolean() { }

	public JsonTypeInfo<Dictionary`2<String, Object>> get_DictionaryStringObject() { }

	[CompilerGenerated]
	[NullableContext(2)]
	protected virtual JsonSerializerOptions get_GeneratedSerializerOptions() { }

	public JsonTypeInfo<GrowableArray`1<Int32>> get_GrowableArrayInt32() { }

	public JsonTypeInfo<Int32> get_Int32() { }

	public JsonTypeInfo<Object> get_Object() { }

	[CompilerGenerated]
	private static JsonSerializerOptions get_s_defaultOptions() { }

	public JsonTypeInfo<String> get_String() { }

	private JsonConverter GetRuntimeProvidedCustomConverter(Type type) { }

	public virtual JsonTypeInfo GetTypeInfo(Type type) { }

	[NullableContext(0)]
	private static void GrowableArrayInt32SerializeHandler(Utf8JsonWriter writer, GrowableArray<Int32> value) { }

}

