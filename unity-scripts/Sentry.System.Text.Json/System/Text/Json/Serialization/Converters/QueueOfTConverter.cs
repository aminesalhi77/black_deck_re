using System.Collections.Generic;

namespace System.Text.Json.Serialization.Converters;

internal sealed class QueueOfTConverter<TCollection, TElement> : IEnumerableDefaultConverter<TCollection, TElement> where TCollection : Queue<TElement>
{
}
