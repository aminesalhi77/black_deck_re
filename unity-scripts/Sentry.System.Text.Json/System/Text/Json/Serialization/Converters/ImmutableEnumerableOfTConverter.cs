using System.Collections.Generic;

namespace System.Text.Json.Serialization.Converters;

internal class ImmutableEnumerableOfTConverter<TCollection, TElement> : IEnumerableDefaultConverter<TCollection, TElement> where TCollection : IEnumerable<TElement>
{
	internal sealed override bool CanHaveIdMetadata => false;
}
