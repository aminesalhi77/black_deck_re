namespace System.Text.Json.Serialization.Metadata;

[Nullable(0)]
[NullableContext(2)]
internal sealed class JsonCollectionInfoValues
{
	[CompilerGenerated]
	private readonly Func<TCollection> <ObjectCreator>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly JsonTypeInfo <KeyInfo>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly JsonTypeInfo <ElementInfo>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly JsonNumberHandling <NumberHandling>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Action<Utf8JsonWriter, TCollection> <SerializeHandler>k__BackingField; //Field offset: 0x0

	[Nullable(1)]
	public JsonTypeInfo ElementInfo
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 8
	}

	public JsonTypeInfo KeyInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public JsonNumberHandling NumberHandling
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public Func<TCollection> ObjectCreator
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public Action<Utf8JsonWriter, TCollection> SerializeHandler
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public JsonCollectionInfoValues`1() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public JsonTypeInfo get_ElementInfo() { }

	[CompilerGenerated]
	public JsonTypeInfo get_KeyInfo() { }

	[CompilerGenerated]
	public JsonNumberHandling get_NumberHandling() { }

	[CompilerGenerated]
	public Func<TCollection> get_ObjectCreator() { }

	[CompilerGenerated]
	public Action<Utf8JsonWriter, TCollection> get_SerializeHandler() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_ElementInfo(JsonTypeInfo value) { }

	[CompilerGenerated]
	public void set_KeyInfo(JsonTypeInfo value) { }

	[CompilerGenerated]
	public void set_NumberHandling(JsonNumberHandling value) { }

	[CompilerGenerated]
	public void set_ObjectCreator(Func<TCollection> value) { }

	[CompilerGenerated]
	public void set_SerializeHandler(Action<Utf8JsonWriter, TCollection> value) { }

}

