using System.Collections.Generic;

namespace System.Text.Json.Serialization.Converters;

internal sealed class ISetOfTConverter<TCollection, TElement> : IEnumerableDefaultConverter<TCollection, TElement> where TCollection : ISet<TElement>
{
	internal override Type RuntimeType => null;
}
