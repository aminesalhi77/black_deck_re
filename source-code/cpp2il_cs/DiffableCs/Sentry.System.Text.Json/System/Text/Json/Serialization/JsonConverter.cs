namespace System.Text.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal abstract class JsonConverter
{
	[CompilerGenerated]
	private bool <CanUseDirectReadOrWrite>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <CanBePolymorphic>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private bool <IsValueType>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private bool <IsInternalConverter>k__BackingField; //Field offset: 0x13
	internal bool IsInternalConverterForNumberType; //Field offset: 0x14
	[CompilerGenerated]
	private readonly bool <ConstructorIsParameterized>k__BackingField; //Field offset: 0x15
	[CompilerGenerated]
	private ConstructorInfo <ConstructorInfo>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <RequiresDynamicMemberAccessors>k__BackingField; //Field offset: 0x20

	internal bool CanBePolymorphic
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	internal override bool CanHaveIdMetadata
	{
		internal get { } //Length: 8
	}

	internal bool CanUseDirectReadOrWrite
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[Nullable(2)]
	internal ConstructorInfo ConstructorInfo
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	internal override bool ConstructorIsParameterized
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal abstract ConverterStrategy ConverterStrategy
	{
		internal get { } //Length: 0
	}

	[Nullable(2)]
	internal abstract Type ElementType
	{
		internal get { } //Length: 0
	}

	internal bool IsInternalConverter
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	internal bool IsValueType
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 12
	}

	[Nullable(2)]
	internal abstract Type KeyType
	{
		internal get { } //Length: 0
	}

	internal override bool RequiresDynamicMemberAccessors
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal override Type RuntimeType
	{
		internal get { } //Length: 12
	}

	internal abstract Type TypeToConvert
	{
		internal get { } //Length: 0
	}

	internal JsonConverter() { }

	public abstract bool CanConvert(Type typeToConvert) { }

	internal abstract JsonParameterInfo CreateJsonParameterInfo() { }

	internal abstract JsonPropertyInfo CreateJsonPropertyInfo() { }

	[CompilerGenerated]
	internal bool get_CanBePolymorphic() { }

	internal override bool get_CanHaveIdMetadata() { }

	[CompilerGenerated]
	internal bool get_CanUseDirectReadOrWrite() { }

	[CompilerGenerated]
	internal ConstructorInfo get_ConstructorInfo() { }

	[CompilerGenerated]
	internal override bool get_ConstructorIsParameterized() { }

	internal abstract ConverterStrategy get_ConverterStrategy() { }

	internal abstract Type get_ElementType() { }

	[CompilerGenerated]
	internal bool get_IsInternalConverter() { }

	[CompilerGenerated]
	internal bool get_IsValueType() { }

	internal abstract Type get_KeyType() { }

	[CompilerGenerated]
	internal override bool get_RequiresDynamicMemberAccessors() { }

	internal override Type get_RuntimeType() { }

	internal abstract Type get_TypeToConvert() { }

	internal override void Initialize(JsonSerializerOptions options, JsonTypeInfo jsonTypeInfo = null) { }

	[CompilerGenerated]
	internal void set_CanBePolymorphic(bool value) { }

	[CompilerGenerated]
	internal void set_CanUseDirectReadOrWrite(bool value) { }

	[CompilerGenerated]
	internal void set_ConstructorInfo(ConstructorInfo value) { }

	[CompilerGenerated]
	internal void set_IsInternalConverter(bool value) { }

	[CompilerGenerated]
	internal void set_IsValueType(bool value) { }

	internal bool ShouldFlush(Utf8JsonWriter writer, ref WriteStack state) { }

	internal abstract bool TryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

	internal abstract void WriteAsPropertyNameCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal abstract bool WriteCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

}

