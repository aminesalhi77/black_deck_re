namespace System.Text.Json.Serialization.Converters;

internal class ImmutableEnumerableOfTConverter : IEnumerableDefaultConverter<TCollection, TElement>
{

	internal virtual bool CanHaveIdMetadata
	{
		internal get { } //Length: 8
	}

	public ImmutableEnumerableOfTConverter`2() { }

	internal virtual bool get_CanHaveIdMetadata() { }

}

