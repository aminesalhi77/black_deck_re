using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization.Metadata;

namespace System.Text.Json.Serialization.Converters;

internal sealed class FSharpValueOptionConverter<TValueOption, TElement> : JsonConverter<TValueOption> where TValueOption : struct, IEquatable<TValueOption>
{
	private readonly JsonConverter<TElement> _elementConverter;

	private readonly FSharpCoreReflectionProxy.StructGetter<TValueOption, TElement> _optionValueGetter;

	private readonly Func<TElement, TValueOption> _optionConstructor;

	private readonly ConverterStrategy _converterStrategy;

	internal override ConverterStrategy ConverterStrategy => ConverterStrategy.None;

	internal override Type ElementType => null;

	public override bool HandleNull => false;

	[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
	public FSharpValueOptionConverter(JsonConverter<TElement> elementConverter)
	{
	}

	internal override bool OnTryWrite(Utf8JsonWriter writer, TValueOption value, JsonSerializerOptions options, ref WriteStack state)
	{
		return false;
	}

	public override void Write(Utf8JsonWriter writer, TValueOption value, JsonSerializerOptions options)
	{
	}
}
