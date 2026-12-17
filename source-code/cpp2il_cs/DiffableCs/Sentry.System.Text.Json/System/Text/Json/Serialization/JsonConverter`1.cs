namespace System.Text.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal abstract class JsonConverter : JsonConverter
{
	[CompilerGenerated]
	private bool <HandleNullOnRead>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private bool <HandleNullOnWrite>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <CanBeNull>k__BackingField; //Field offset: 0x0

	internal bool CanBeNull
	{
		[CompilerGenerated]
		internal get { } //Length: 8
	}

	internal virtual ConverterStrategy ConverterStrategy
	{
		internal get { } //Length: 8
	}

	[Nullable(2)]
	internal virtual Type ElementType
	{
		internal get { } //Length: 8
	}

	public override bool HandleNull
	{
		 get { } //Length: 24
	}

	private bool HandleNullOnRead
	{
		[CompilerGenerated]
		private set { } //Length: 12
	}

	internal bool HandleNullOnWrite
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	[Nullable(2)]
	internal virtual Type KeyType
	{
		internal get { } //Length: 8
	}

	internal virtual Type TypeToConvert
	{
		internal get { } //Length: 100
	}

	protected private JsonConverter`1() { }

	public virtual bool CanConvert(Type typeToConvert) { }

	internal virtual JsonParameterInfo CreateJsonParameterInfo() { }

	internal virtual JsonPropertyInfo CreateJsonPropertyInfo() { }

	[CompilerGenerated]
	internal bool get_CanBeNull() { }

	internal virtual ConverterStrategy get_ConverterStrategy() { }

	internal virtual Type get_ElementType() { }

	public override bool get_HandleNull() { }

	[CompilerGenerated]
	internal bool get_HandleNullOnWrite() { }

	internal virtual Type get_KeyType() { }

	internal virtual Type get_TypeToConvert() { }

	private static bool IsNull(T value) { }

	internal override bool OnTryWrite(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state) { }

	[CompilerGenerated]
	private void set_HandleNullOnRead(bool value) { }

	[CompilerGenerated]
	private void set_HandleNullOnWrite(bool value) { }

	internal bool TryWrite(Utf8JsonWriter writer, in T value, JsonSerializerOptions options, ref WriteStack state) { }

	internal virtual bool TryWriteAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

	internal bool TryWriteDataExtensionProperty(Utf8JsonWriter writer, T value, JsonSerializerOptions options, ref WriteStack state) { }

	internal void VerifyWrite(int originalDepth, Utf8JsonWriter writer) { }

	public abstract void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

	public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options) { }

	internal override void WriteAsPropertyNameCore(Utf8JsonWriter writer, T value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal virtual void WriteAsPropertyNameCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, bool isWritingExtensionDataProperty) { }

	internal bool WriteCore(Utf8JsonWriter writer, in T value, JsonSerializerOptions options, ref WriteStack state) { }

	internal virtual bool WriteCoreAsObject(Utf8JsonWriter writer, object value, JsonSerializerOptions options, ref WriteStack state) { }

	internal override void WriteNumberWithCustomHandling(Utf8JsonWriter writer, T value, JsonNumberHandling handling) { }

}

