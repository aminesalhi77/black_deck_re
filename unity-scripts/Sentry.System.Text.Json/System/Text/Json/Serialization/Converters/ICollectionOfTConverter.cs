using System.Collections.Generic;

namespace System.Text.Json.Serialization.Converters;

internal sealed class ICollectionOfTConverter<TCollection, TElement> : IEnumerableDefaultConverter<TCollection, TElement> where TCollection : ICollection<TElement>
{
	internal override Type RuntimeType => null;
}
