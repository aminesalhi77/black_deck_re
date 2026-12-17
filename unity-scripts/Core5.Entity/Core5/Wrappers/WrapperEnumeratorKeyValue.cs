using System;
using System.Collections;
using System.Collections.Generic;

namespace Core5.Wrappers;

internal sealed class WrapperEnumeratorKeyValue : IEnumerator<KeyValuePair<string, object>>, IEnumerator, IDisposable
{
	private readonly IEnumerator<KeyValuePair<uint, Value>> _enumerator;

	public KeyValuePair<string, object> Current => default;

	object IEnumerator.Current => null;

	public WrapperEnumeratorKeyValue(IEnumerator<KeyValuePair<uint, Value>> enumerator)
	{
	}

	public bool MoveNext()
	{
		return false;
	}

	public void Reset()
	{
	}

	public void Dispose()
	{
	}
}
