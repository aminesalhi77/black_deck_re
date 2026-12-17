namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpValueOptionConverter : JsonConverter<TValueOption>
{
	private readonly JsonConverter<TElement> _elementConverter; //Field offset: 0x0
	private readonly StructGetter<TValueOption, TElement> _optionValueGetter; //Field offset: 0x0
	private readonly Func<TElement, TValueOption> _optionConstructor; //Field offset: 0x0
	private readonly ConverterStrategy _converterStrategy; //Field offset: 0x0

	internal virtual ConverterStrategy ConverterStrategy
	{
		internal get { } //Length: 8
	}

	internal virtual Type ElementType
	{
		internal get { } //Length: 100
	}

	public virtual bool HandleNull
	{
		 get { } //Length: 8
	}

	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpValueOptionConverter`2(JsonConverter<TElement> elementConverter) { }

	internal virtual ConverterStrategy get_ConverterStrategy() { }

	internal virtual Type get_ElementType() { }

	public virtual bool get_HandleNull() { }

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, TValueOption value, JsonSerializerOptions options, ref WriteStack state) { }

	public virtual void Write(Utf8JsonWriter writer, TValueOption value, JsonSerializerOptions options) { }

}

