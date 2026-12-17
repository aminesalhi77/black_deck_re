namespace System.Text.Json.Serialization.Metadata;

internal abstract class GenericMethodHolder
{

	public abstract object DefaultValue
	{
		 get { } //Length: 0
	}

	protected GenericMethodHolder() { }

	public static GenericMethodHolder CreateHolder(Type type) { }

	public abstract object get_DefaultValue() { }

	public abstract bool IsDefaultValue(object value) { }

}

