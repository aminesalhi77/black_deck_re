namespace System.Text.Json.Serialization;

internal abstract class JsonObjectConverter : JsonResumableConverter<T>
{

	internal virtual ConverterStrategy ConverterStrategy
	{
		internal get { } //Length: 8
	}

	internal virtual Type ElementType
	{
		internal get { } //Length: 8
	}

	protected JsonObjectConverter`1() { }

	internal virtual ConverterStrategy get_ConverterStrategy() { }

	internal virtual Type get_ElementType() { }

}

