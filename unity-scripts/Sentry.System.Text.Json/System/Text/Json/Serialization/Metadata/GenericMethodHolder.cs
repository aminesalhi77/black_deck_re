namespace System.Text.Json.Serialization.Metadata;

internal abstract class GenericMethodHolder
{
	public abstract object DefaultValue { get; }

	public abstract bool IsDefaultValue(object value);

	public static GenericMethodHolder CreateHolder(Type type)
	{
		return null;
	}
}
internal sealed class GenericMethodHolder<T> : GenericMethodHolder
{
	public override object DefaultValue => null;

	public override bool IsDefaultValue(object value)
	{
		return false;
	}
}
