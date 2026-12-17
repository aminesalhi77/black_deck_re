namespace System.Text.Json.Serialization;

internal abstract class JsonObjectConverter<T> : JsonResumableConverter<T>
{
	internal sealed override ConverterStrategy ConverterStrategy => ConverterStrategy.None;

	internal sealed override Type ElementType => null;
}
