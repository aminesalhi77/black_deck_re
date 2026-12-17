using System.Collections.Generic;

namespace System.Collections.Immutable;

internal class ImmutableDictionaryDebuggerProxy<TKey, TValue> : ImmutableEnumerableDebuggerProxy<KeyValuePair<TKey, TValue>> where TKey : notnull where TValue : notnull
{
}
