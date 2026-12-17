using System.Collections.Generic;

namespace System.Text.Json.Serialization.Converters;

internal sealed class StackOfTConverter<TCollection, TElement> : IEnumerableDefaultConverter<TCollection, TElement> where TCollection : Stack<TElement>
{
}
