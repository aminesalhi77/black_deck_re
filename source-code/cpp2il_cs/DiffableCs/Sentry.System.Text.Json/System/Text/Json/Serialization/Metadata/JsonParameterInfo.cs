namespace System.Text.Json.Serialization.Metadata;

internal abstract class JsonParameterInfo
{
	[CompilerGenerated]
	private JsonConverter <ConverterBase>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <MatchingPropertyCanBeNull>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private object <DefaultValue>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <IgnoreDefaultValuesOnRead>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private JsonSerializerOptions <Options>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Byte[] <NameAsUtf8Bytes>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Nullable<JsonNumberHandling> <NumberHandling>k__BackingField; //Field offset: 0x40
	public JsonParameterInfoValues ClrInfo; //Field offset: 0x48
	[CompilerGenerated]
	private Type <RuntimePropertyType>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <ShouldDeserialize>k__BackingField; //Field offset: 0x58

	private JsonConverter ConverterBase
	{
		[CompilerGenerated]
		private set { } //Length: 8
	}

	 object DefaultValue
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private bool IgnoreDefaultValuesOnRead
	{
		[CompilerGenerated]
		private set { } //Length: 12
	}

	private bool MatchingPropertyCanBeNull
	{
		[CompilerGenerated]
		private set { } //Length: 12
	}

	private Byte[] NameAsUtf8Bytes
	{
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private Nullable<JsonNumberHandling> NumberHandling
	{
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public JsonSerializerOptions Options
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Type RuntimePropertyType
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private bool ShouldDeserialize
	{
		[CompilerGenerated]
		private set { } //Length: 12
	}

	protected JsonParameterInfo() { }

	public static JsonParameterInfo CreateIgnoredParameterPlaceholder(JsonParameterInfoValues parameterInfo, JsonPropertyInfo matchingProperty, bool sourceGenMode) { }

	public override void Initialize(JsonParameterInfoValues parameterInfo, JsonPropertyInfo matchingProperty, JsonSerializerOptions options) { }

	[CompilerGenerated]
	private void set_ConverterBase(JsonConverter value) { }

	[CompilerGenerated]
	 void set_DefaultValue(object value) { }

	[CompilerGenerated]
	private void set_IgnoreDefaultValuesOnRead(bool value) { }

	[CompilerGenerated]
	private void set_MatchingPropertyCanBeNull(bool value) { }

	[CompilerGenerated]
	private void set_NameAsUtf8Bytes(Byte[] value) { }

	[CompilerGenerated]
	private void set_NumberHandling(Nullable<JsonNumberHandling> value) { }

	[CompilerGenerated]
	public void set_Options(JsonSerializerOptions value) { }

	[CompilerGenerated]
	public void set_RuntimePropertyType(Type value) { }

	[CompilerGenerated]
	private void set_ShouldDeserialize(bool value) { }

}

