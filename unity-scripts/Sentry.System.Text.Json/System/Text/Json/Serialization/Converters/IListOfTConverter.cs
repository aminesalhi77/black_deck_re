using System.Collections.Generic;

namespace System.Text.Json.Serialization.Converters;

internal sealed class IListOfTConverter<TCollection, TElement> : IEnumerableDefaultConverter<TCollection, TElement> where TCollection : IList<TElement>
{
	internal override Type RuntimeType => null;
}
