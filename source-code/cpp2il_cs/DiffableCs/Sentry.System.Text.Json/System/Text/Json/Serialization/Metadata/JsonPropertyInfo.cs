namespace System.Text.Json.Serialization.Metadata;

[DebuggerDisplay("MemberInfo={MemberInfo}")]
[EditorBrowsable(EditorBrowsableState::Never (1))]
[Nullable(0)]
[NullableContext(1)]
internal abstract class JsonPropertyInfo
{
	internal static readonly JsonPropertyInfo s_missingProperty; //Field offset: 0x0
	private JsonTypeInfo _runtimeTypeInfo; //Field offset: 0x10
	internal ConverterStrategy ConverterStrategy; //Field offset: 0x18
	[CompilerGenerated]
	private Type <DeclaredPropertyType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <HasGetter>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <HasSetter>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private bool <IgnoreDefaultValuesOnRead>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	private bool <IgnoreDefaultValuesOnWrite>k__BackingField; //Field offset: 0x2B
	[CompilerGenerated]
	private bool <IsForTypeInfo>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private string <NameAsString>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Byte[] <NameAsUtf8Bytes>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Byte[] <EscapedNameSection>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private JsonSerializerOptions <Options>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private int <Order>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Type <DeclaringType>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private MemberInfo <MemberInfo>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private Type <RuntimePropertyType>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private bool <ShouldSerialize>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <ShouldDeserialize>k__BackingField; //Field offset: 0x71
	[CompilerGenerated]
	private bool <IsIgnored>k__BackingField; //Field offset: 0x72
	[CompilerGenerated]
	private bool <SrcGen_HasJsonInclude>k__BackingField; //Field offset: 0x73
	[CompilerGenerated]
	private bool <SrcGen_IsExtensionData>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	private bool <SrcGen_IsPublic>k__BackingField; //Field offset: 0x75
	[CompilerGenerated]
	private Nullable<JsonNumberHandling> <NumberHandling>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private bool <PropertyTypeCanBeNull>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private MemberTypes <MemberType>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private string <ClrName>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private bool <IsVirtual>k__BackingField; //Field offset: 0x90

	[Nullable(2)]
	internal string ClrName
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal abstract JsonConverter ConverterBase
	{
		internal get { } //Length: 0
		internal set { } //Length: 0
	}

	internal Type DeclaredPropertyType
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal Type DeclaringType
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	[Nullable(2)]
	internal abstract object DefaultValue
	{
		internal get { } //Length: 0
	}

	internal Byte[] EscapedNameSection
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal bool HasGetter
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	internal bool HasSetter
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	internal bool IgnoreDefaultValuesOnRead
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	internal bool IgnoreDefaultValuesOnWrite
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	internal bool IsForTypeInfo
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	internal bool IsIgnored
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	internal bool IsVirtual
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[Nullable(2)]
	internal MemberInfo MemberInfo
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal MemberTypes MemberType
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal string NameAsString
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal Byte[] NameAsUtf8Bytes
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal Nullable<JsonNumberHandling> NumberHandling
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal JsonSerializerOptions Options
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal int Order
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal bool PropertyTypeCanBeNull
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[Nullable(2)]
	internal Type RuntimePropertyType
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal JsonTypeInfo RuntimeTypeInfo
	{
		internal get { } //Length: 80
		internal set { } //Length: 8
	}

	internal bool ShouldDeserialize
	{
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	internal bool ShouldSerialize
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	internal bool SrcGen_HasJsonInclude
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal bool SrcGen_IsExtensionData
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal bool SrcGen_IsPublic
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	private static JsonPropertyInfo() { }

	internal JsonPropertyInfo() { }

	internal static JsonPropertyInfo CreateIgnoredPropertyPlaceholder(MemberInfo memberInfo, Type memberType, bool isVirtual, JsonSerializerOptions options) { }

	internal void DetermineIgnoreCondition(Nullable<JsonIgnoreCondition> ignoreCondition) { }

	internal void DetermineNumberHandlingForProperty(Nullable<JsonNumberHandling> propertyNumberHandling, Nullable<JsonNumberHandling> declaringTypeNumberHandling) { }

	internal void DetermineNumberHandlingForTypeInfo(Nullable<JsonNumberHandling> numberHandling) { }

	private void DeterminePropertyName() { }

	internal void DetermineSerializationCapabilities(Nullable<JsonIgnoreCondition> ignoreCondition) { }

	[CompilerGenerated]
	internal string get_ClrName() { }

	internal abstract JsonConverter get_ConverterBase() { }

	[CompilerGenerated]
	internal Type get_DeclaredPropertyType() { }

	[CompilerGenerated]
	internal Type get_DeclaringType() { }

	internal abstract object get_DefaultValue() { }

	[CompilerGenerated]
	internal Byte[] get_EscapedNameSection() { }

	[CompilerGenerated]
	internal bool get_HasGetter() { }

	[CompilerGenerated]
	internal bool get_HasSetter() { }

	[CompilerGenerated]
	internal bool get_IgnoreDefaultValuesOnRead() { }

	[CompilerGenerated]
	internal bool get_IgnoreDefaultValuesOnWrite() { }

	[CompilerGenerated]
	internal bool get_IsForTypeInfo() { }

	[CompilerGenerated]
	internal bool get_IsIgnored() { }

	[CompilerGenerated]
	internal bool get_IsVirtual() { }

	[CompilerGenerated]
	internal MemberInfo get_MemberInfo() { }

	[CompilerGenerated]
	internal MemberTypes get_MemberType() { }

	[CompilerGenerated]
	internal string get_NameAsString() { }

	[CompilerGenerated]
	internal Byte[] get_NameAsUtf8Bytes() { }

	[CompilerGenerated]
	internal Nullable<JsonNumberHandling> get_NumberHandling() { }

	[CompilerGenerated]
	internal JsonSerializerOptions get_Options() { }

	[CompilerGenerated]
	internal int get_Order() { }

	[CompilerGenerated]
	internal bool get_PropertyTypeCanBeNull() { }

	[CompilerGenerated]
	internal Type get_RuntimePropertyType() { }

	internal JsonTypeInfo get_RuntimeTypeInfo() { }

	[CompilerGenerated]
	internal bool get_ShouldSerialize() { }

	[CompilerGenerated]
	internal bool get_SrcGen_HasJsonInclude() { }

	[CompilerGenerated]
	internal bool get_SrcGen_IsExtensionData() { }

	[CompilerGenerated]
	internal bool get_SrcGen_IsPublic() { }

	internal static TAttribute GetAttribute(MemberInfo memberInfo) { }

	internal abstract bool GetMemberAndWriteJson(object obj, ref WriteStack state, Utf8JsonWriter writer) { }

	internal abstract bool GetMemberAndWriteJsonExtensionData(object obj, ref WriteStack state, Utf8JsonWriter writer) { }

	internal override void GetPolicies(Nullable<JsonIgnoreCondition> ignoreCondition, Nullable<JsonNumberHandling> declaringTypeNumberHandling) { }

	internal static JsonPropertyInfo GetPropertyPlaceholder() { }

	internal override void Initialize(Type parentClassType, Type declaredPropertyType, Type runtimePropertyType, ConverterStrategy runtimeClassType, MemberInfo memberInfo, bool isVirtual, JsonConverter converter, Nullable<JsonIgnoreCondition> ignoreCondition, Nullable<JsonNumberHandling> parentTypeNumberHandling, JsonSerializerOptions options) { }

	internal abstract void InitializeForTypeInfo(Type declaredType, JsonTypeInfo runtimeTypeInfo, JsonConverter converter, JsonSerializerOptions options) { }

	private bool NumberHandingIsApplicable() { }

	[CompilerGenerated]
	internal void set_ClrName(string value) { }

	internal abstract void set_ConverterBase(JsonConverter value) { }

	[CompilerGenerated]
	internal void set_DeclaredPropertyType(Type value) { }

	[CompilerGenerated]
	internal void set_DeclaringType(Type value) { }

	[CompilerGenerated]
	internal void set_EscapedNameSection(Byte[] value) { }

	[CompilerGenerated]
	internal void set_HasGetter(bool value) { }

	[CompilerGenerated]
	internal void set_HasSetter(bool value) { }

	[CompilerGenerated]
	private void set_IgnoreDefaultValuesOnRead(bool value) { }

	[CompilerGenerated]
	private void set_IgnoreDefaultValuesOnWrite(bool value) { }

	[CompilerGenerated]
	internal void set_IsForTypeInfo(bool value) { }

	[CompilerGenerated]
	internal void set_IsIgnored(bool value) { }

	[CompilerGenerated]
	internal void set_IsVirtual(bool value) { }

	[CompilerGenerated]
	private void set_MemberInfo(MemberInfo value) { }

	[CompilerGenerated]
	internal void set_MemberType(MemberTypes value) { }

	[CompilerGenerated]
	internal void set_NameAsString(string value) { }

	[CompilerGenerated]
	internal void set_NameAsUtf8Bytes(Byte[] value) { }

	[CompilerGenerated]
	internal void set_NumberHandling(Nullable<JsonNumberHandling> value) { }

	[CompilerGenerated]
	internal void set_Options(JsonSerializerOptions value) { }

	[CompilerGenerated]
	internal void set_Order(int value) { }

	[CompilerGenerated]
	internal void set_PropertyTypeCanBeNull(bool value) { }

	[CompilerGenerated]
	internal void set_RuntimePropertyType(Type value) { }

	internal void set_RuntimeTypeInfo(JsonTypeInfo value) { }

	[CompilerGenerated]
	internal void set_ShouldDeserialize(bool value) { }

	[CompilerGenerated]
	internal void set_ShouldSerialize(bool value) { }

}

