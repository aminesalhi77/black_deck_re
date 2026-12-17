namespace System.Text.Json;

[DebuggerDisplay("ConverterStrategy.{JsonTypeInfo.PropertyInfoForTypeInfo.ConverterStrategy}, {JsonTypeInfo.Type.Name}")]
internal struct ReadStackFrame
{
	public JsonPropertyInfo JsonPropertyInfo; //Field offset: 0x0
	public StackFramePropertyState PropertyState; //Field offset: 0x8
	public bool UseExtensionProperty; //Field offset: 0x9
	public Byte[] JsonPropertyName; //Field offset: 0x10
	public string JsonPropertyNameAsString; //Field offset: 0x18
	public object DictionaryKey; //Field offset: 0x20
	public int OriginalDepth; //Field offset: 0x28
	public JsonTokenType OriginalTokenType; //Field offset: 0x2C
	public object ReturnValue; //Field offset: 0x30
	public JsonTypeInfo JsonTypeInfo; //Field offset: 0x38
	public StackFrameObjectState ObjectState; //Field offset: 0x40
	public LargeJsonObjectExtensionDataSerializationState LargeJsonObjectExtensionDataSerializationState; //Field offset: 0x48
	public bool ValidateEndTokenOnArray; //Field offset: 0x50
	public int PropertyIndex; //Field offset: 0x54
	public List<PropertyRef> PropertyRefCache; //Field offset: 0x58
	public int CtorArgumentStateIndex; //Field offset: 0x60
	public ArgumentState CtorArgumentState; //Field offset: 0x68
	public Nullable<JsonNumberHandling> NumberHandling; //Field offset: 0x70

}

