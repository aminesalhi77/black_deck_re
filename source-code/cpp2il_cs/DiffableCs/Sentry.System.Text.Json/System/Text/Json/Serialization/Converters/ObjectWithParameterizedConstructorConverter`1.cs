namespace System.Text.Json.Serialization.Converters;

internal abstract class ObjectWithParameterizedConstructorConverter : ObjectDefaultConverter<T>
{

	internal virtual bool ConstructorIsParameterized
	{
		internal get { } //Length: 8
	}

	protected ObjectWithParameterizedConstructorConverter`1() { }

	internal virtual bool get_ConstructorIsParameterized() { }

}

