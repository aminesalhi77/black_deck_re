using System.Diagnostics.CodeAnalysis;

namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpOptionConverter<TOption, TElement> : JsonConverter<TOption> where TOption : class
{
	private readonly JsonConverter<TElement> _elementConverter;

	private readonly Func<TOption, TElement> _optionValueGetter;

	private readonly Func<TElement, TOption> _optionConstructor;

	private readonly ConverterStrategy _converterStrategy;

	internal override ConverterStrategy ConverterStrategy => ConverterStrategy.None;

	internal override Type ElementType => null;

	public override bool HandleNull => false;

	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpOptionConverter(JsonConverter<TElement> elementConverter)
	{
	}

	internal override bool OnTryWrite(Utf8JsonWriter writer, TOption value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	public override void Write(Utf8JsonWriter writer, TOption value, JsonSerializerOptions options)
	{
	}
}
