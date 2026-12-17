namespace System.Text.Json;

[Nullable(0)]
[NullableContext(2)]
internal sealed class JsonSerializerOptions
{
	[CompilerGenerated]
	private struct <>c__DisplayClass4_0
	{
		public Dictionary<Type, JsonConverter> converters; //Field offset: 0x0

	}

	public static class TrackedOptionsInstances
	{
		[CompilerGenerated]
		private static readonly ConditionalWeakTable<JsonSerializerOptions, Object> <All>k__BackingField; //Field offset: 0x0

		public static ConditionalWeakTable<JsonSerializerOptions, Object> All
		{
			[CompilerGenerated]
			 get { } //Length: 88
		}

		private static TrackedOptionsInstances() { }

		[CompilerGenerated]
		public static ConditionalWeakTable<JsonSerializerOptions, Object> get_All() { }

	}

	private static Dictionary<Type, JsonConverter> s_defaultSimpleConverters; //Field offset: 0x0
	private static JsonConverter[] s_defaultFactoryConverters; //Field offset: 0x8
	internal static readonly JsonSerializerOptions s_defaultOptions; //Field offset: 0x10
	private readonly ConcurrentDictionary<Type, JsonConverter> _converters; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IList<JsonConverter> <Converters>k__BackingField; //Field offset: 0x18
	private readonly ConcurrentDictionary<Type, JsonTypeInfo> _classes; //Field offset: 0x20
	[CompilerGenerated]
	private JsonTypeInfo <_lastClass>k__BackingField; //Field offset: 0x28
	internal JsonSerializerContext _context; //Field offset: 0x30
	private Func<Type, JsonSerializerOptions, JsonTypeInfo> _typeInfoCreationFunc; //Field offset: 0x38
	private MemberAccessor _memberAccessorStrategy; //Field offset: 0x40
	private JsonNamingPolicy _dictionaryKeyPolicy; //Field offset: 0x48
	private JsonNamingPolicy _jsonPropertyNamingPolicy; //Field offset: 0x50
	private ReferenceHandler _referenceHandler; //Field offset: 0x58
	private JavaScriptEncoder _encoder; //Field offset: 0x60
	private JsonIgnoreCondition _defaultIgnoreCondition; //Field offset: 0x68
	private JsonNumberHandling _numberHandling; //Field offset: 0x6C
	private int _defaultBufferSize; //Field offset: 0x70
	private bool _haveTypesBeenCreated; //Field offset: 0x74
	private bool _ignoreNullValues; //Field offset: 0x75
	private bool _ignoreReadOnlyProperties; //Field offset: 0x76
	private bool _ignoreReadonlyFields; //Field offset: 0x77
	private bool _includeFields; //Field offset: 0x78
	private bool _propertyNameCaseInsensitive; //Field offset: 0x79
	private bool _writeIndented; //Field offset: 0x7A
	[CompilerGenerated]
	private int <EffectiveMaxDepth>k__BackingField; //Field offset: 0x7C
	internal ReferenceHandlingStrategy ReferenceHandlingStrategy; //Field offset: 0x80
	[CompilerGenerated]
	private bool <IsInitializedForReflectionSerializer>k__BackingField; //Field offset: 0x84

	private JsonTypeInfo _lastClass
	{
		[CompilerGenerated]
		private get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(1)]
	public IList<JsonConverter> Converters
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	public int DefaultBufferSize
	{
		 get { } //Length: 8
	}

	public JsonIgnoreCondition DefaultIgnoreCondition
	{
		 get { } //Length: 8
		 set { } //Length: 232
	}

	public JsonNamingPolicy DictionaryKeyPolicy
	{
		 get { } //Length: 8
	}

	internal int EffectiveMaxDepth
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	public JavaScriptEncoder Encoder
	{
		 get { } //Length: 8
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[Obsolete("JsonSerializerOptions.IgnoreNullValues is obsolete. To ignore null values when serializing, set DefaultIgnoreCondition to JsonIgnoreCondition.WhenWritingNull.", DiagnosticId = "SYSLIB0020", UrlFormat = "https://aka.ms/dotnet-warnings/{0}")]
	public bool IgnoreNullValues
	{
		 get { } //Length: 8
	}

	public bool IgnoreReadOnlyFields
	{
		 get { } //Length: 8
		 set { } //Length: 60
	}

	public bool IgnoreReadOnlyProperties
	{
		 get { } //Length: 8
		 set { } //Length: 60
	}

	public bool IncludeFields
	{
		 get { } //Length: 8
		 set { } //Length: 60
	}

	internal bool IsInitializedForReflectionSerializer
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[Nullable(1)]
	internal MemberAccessor MemberAccessorStrategy
	{
		internal get { } //Length: 112
	}

	public JsonNumberHandling NumberHandling
	{
		 get { } //Length: 8
	}

	public bool PropertyNameCaseInsensitive
	{
		 get { } //Length: 8
	}

	public JsonNamingPolicy PropertyNamingPolicy
	{
		 get { } //Length: 8
	}

	public ReferenceHandler ReferenceHandler
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	public bool WriteIndented
	{
		 get { } //Length: 8
		 set { } //Length: 60
	}

	private static JsonSerializerOptions() { }

	public JsonSerializerOptions() { }

	[CompilerGenerated]
	internal static void <GetDefaultSimpleConverters>g__Add|4_0(JsonConverter converter, ref <>c__DisplayClass4_0 unnamed_param_1) { }

	[CompilerGenerated]
	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	internal static JsonTypeInfo <InitializeForReflectionSerializer>g__CreateJsonTypeInfo|112_0(Type type, JsonSerializerOptions options) { }

	internal JsonConverter DetermineConverter(Type parentClassType, Type runtimePropertyType, MemberInfo memberInfo) { }

	[CompilerGenerated]
	private JsonTypeInfo get__lastClass() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public IList<JsonConverter> get_Converters() { }

	public int get_DefaultBufferSize() { }

	public JsonIgnoreCondition get_DefaultIgnoreCondition() { }

	public JsonNamingPolicy get_DictionaryKeyPolicy() { }

	[CompilerGenerated]
	internal int get_EffectiveMaxDepth() { }

	public JavaScriptEncoder get_Encoder() { }

	public bool get_IgnoreNullValues() { }

	public bool get_IgnoreReadOnlyFields() { }

	public bool get_IgnoreReadOnlyProperties() { }

	public bool get_IncludeFields() { }

	[CompilerGenerated]
	internal bool get_IsInitializedForReflectionSerializer() { }

	internal MemberAccessor get_MemberAccessorStrategy() { }

	public JsonNumberHandling get_NumberHandling() { }

	public bool get_PropertyNameCaseInsensitive() { }

	public JsonNamingPolicy get_PropertyNamingPolicy() { }

	public ReferenceHandler get_ReferenceHandler() { }

	public bool get_WriteIndented() { }

	private static Attribute GetAttributeThatCanHaveMultiple(Type classType, Type attributeType, MemberInfo memberInfo) { }

	internal static Attribute GetAttributeThatCanHaveMultiple(Type classType, Type attributeType) { }

	private static Attribute GetAttributeThatCanHaveMultiple(Type attributeType, Type classType, MemberInfo memberInfo, Object[] attributes) { }

	internal JsonTypeInfo GetClassFromContextOrCreate(Type type) { }

	private JsonConverter GetConverterFromAttribute(JsonConverterAttribute converterAttribute, Type typeToConvert, Type classTypeAttributeIsOn, MemberInfo memberInfo) { }

	internal JsonConverter GetConverterInternal(Type typeToConvert) { }

	private static Dictionary<Type, JsonConverter> GetDefaultSimpleConverters() { }

	internal JsonTypeInfo GetOrAddClass(Type type) { }

	internal JsonTypeInfo GetOrAddClassForRootType(Type type) { }

	internal JsonWriterOptions GetWriterOptions() { }

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	internal void InitializeForReflectionSerializer() { }

	[RequiresUnreferencedCode("JSON serialization and deserialization might require types that cannot be statically analyzed. Use the overload that takes a JsonTypeInfo or JsonSerializerContext, or make sure all of the required types are preserved.")]
	private void RootBuiltInConverters() { }

	[CompilerGenerated]
	private void set__lastClass(JsonTypeInfo value) { }

	public void set_DefaultIgnoreCondition(JsonIgnoreCondition value) { }

	public void set_IgnoreReadOnlyFields(bool value) { }

	public void set_IgnoreReadOnlyProperties(bool value) { }

	public void set_IncludeFields(bool value) { }

	[CompilerGenerated]
	internal void set_IsInitializedForReflectionSerializer(bool value) { }

	public void set_ReferenceHandler(ReferenceHandler value) { }

	public void set_WriteIndented(bool value) { }

	private static void TrackOptionsInstance(JsonSerializerOptions options) { }

	internal bool TryGetClass(Type type, out JsonTypeInfo jsonTypeInfo) { }

	internal bool TryGetDefaultSimpleConverter(Type typeToConvert, out JsonConverter converter) { }

	internal bool TypeIsCached(Type type) { }

	internal void VerifyMutable() { }

}

