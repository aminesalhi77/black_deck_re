namespace System.Text.Json;

[DebuggerDisplay("ConverterStrategy.{JsonTypeInfo.PropertyInfoForTypeInfo.ConverterStrategy}, {JsonTypeInfo.Type.Name}")]
internal struct WriteStackFrame
{
	public IEnumerator CollectionEnumerator; //Field offset: 0x0
	public IAsyncDisposable AsyncDisposable; //Field offset: 0x8
	public bool AsyncEnumeratorIsPendingCompletion; //Field offset: 0x10
	public JsonPropertyInfo DeclaredJsonPropertyInfo; //Field offset: 0x18
	public bool IsWritingExtensionDataProperty; //Field offset: 0x20
	public JsonTypeInfo JsonTypeInfo; //Field offset: 0x28
	public int OriginalDepth; //Field offset: 0x30
	public bool ProcessedStartToken; //Field offset: 0x34
	public bool ProcessedEndToken; //Field offset: 0x35
	public StackFramePropertyState PropertyState; //Field offset: 0x36
	public int EnumeratorIndex; //Field offset: 0x38
	public string JsonPropertyNameAsString; //Field offset: 0x40
	public MetadataPropertyName MetadataPropertyName; //Field offset: 0x48
	private JsonPropertyInfo PolymorphicJsonPropertyInfo; //Field offset: 0x50
	public Nullable<JsonNumberHandling> NumberHandling; //Field offset: 0x58

	public void EndDictionaryElement() { }

	public void EndProperty() { }

	public JsonPropertyInfo GetPolymorphicJsonPropertyInfo() { }

	public JsonConverter InitializeReEntry(Type type, JsonSerializerOptions options) { }

}

