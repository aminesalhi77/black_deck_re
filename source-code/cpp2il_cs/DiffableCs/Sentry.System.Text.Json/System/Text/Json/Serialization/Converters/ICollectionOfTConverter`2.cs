namespace System.Text.Json.Serialization.Converters;

internal sealed class ICollectionOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{

	internal virtual Type RuntimeType
	{
		internal get { } //Length: 200
	}

	public ICollectionOfTConverter`2() { }

	internal virtual Type get_RuntimeType() { }

}

