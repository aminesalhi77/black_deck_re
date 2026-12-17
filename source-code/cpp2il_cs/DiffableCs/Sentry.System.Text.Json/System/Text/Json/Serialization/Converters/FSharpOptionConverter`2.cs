namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpOptionConverter : JsonConverter<TOption>
{
	private readonly JsonConverter<TElement> _elementConverter; //Field offset: 0x0
	private readonly Func<TOption, TElement> _optionValueGetter; //Field offset: 0x0
	private readonly Func<TElement, TOption> _optionConstructor; //Field offset: 0x0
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
	public FSharpOptionConverter`2(JsonConverter<TElement> elementConverter) { }

	internal virtual ConverterStrategy get_ConverterStrategy() { }

	internal virtual Type get_ElementType() { }

	public virtual bool get_HandleNull() { }

	internal virtual bool OnTryWrite(Utf8JsonWriter writer, TOption value, JsonSerializerOptions options, ref WriteStack state) { }

	public virtual void Write(Utf8JsonWriter writer, TOption value, JsonSerializerOptions options) { }

}

