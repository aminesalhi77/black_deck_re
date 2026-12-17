namespace System.Text.Json.Serialization.Converters;

internal sealed class IEnumerableOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{

	internal virtual Type RuntimeType
	{
		internal get { } //Length: 100
	}

	public IEnumerableOfTConverter`2() { }

	internal virtual Type get_RuntimeType() { }

}

