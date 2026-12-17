namespace System.Text.Json.Serialization.Metadata;

internal sealed class JsonPropertyInfo : JsonPropertyInfo
{
	private bool _converterIsExternalAndPolymorphic; //Field offset: 0x0
	private bool _propertyTypeEqualsTypeToConvert; //Field offset: 0x0
	[CompilerGenerated]
	private Func<Object, T> <Get>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Action<Object, T> <Set>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private JsonConverter<T> <Converter>k__BackingField; //Field offset: 0x0

	public internal JsonConverter<T> Converter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal virtual JsonConverter ConverterBase
	{
		internal get { } //Length: 8
		internal set { } //Length: 124
	}

	internal virtual object DefaultValue
	{
		internal get { } //Length: 44
	}

	internal Func<Object, T> Get
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal Action<Object, T> Set
	{
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public JsonPropertyInfo`1() { }

	[CompilerGenerated]
	public JsonConverter<T> get_Converter() { }

	internal virtual JsonConverter get_ConverterBase() { }

	internal virtual object get_DefaultValue() { }

	[CompilerGenerated]
	internal Func<Object, T> get_Get() { }

	internal virtual bool GetMemberAndWriteJson(object obj, ref WriteStack state, Utf8JsonWriter writer) { }

	internal virtual bool GetMemberAndWriteJsonExtensionData(object obj, ref WriteStack state, Utf8JsonWriter writer) { }

	internal virtual void Initialize(Type parentClassType, Type declaredPropertyType, Type runtimePropertyType, ConverterStrategy runtimeClassType, MemberInfo memberInfo, bool isVirtual, JsonConverter converter, Nullable<JsonIgnoreCondition> ignoreCondition, Nullable<JsonNumberHandling> parentTypeNumberHandling, JsonSerializerOptions options) { }

	internal virtual void InitializeForTypeInfo(Type declaredType, JsonTypeInfo runtimeTypeInfo, JsonConverter converter, JsonSerializerOptions options) { }

	[CompilerGenerated]
	internal void set_Converter(JsonConverter<T> value) { }

	internal virtual void set_ConverterBase(JsonConverter value) { }

	[CompilerGenerated]
	internal void set_Get(Func<Object, T> value) { }

	[CompilerGenerated]
	internal void set_Set(Action<Object, T> value) { }

}

