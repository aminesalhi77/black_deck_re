using System;
using System.Collections;
using System.Collections.Generic;

namespace Core5.Wrappers;

public sealed class WrapperEnumeratorKeys : IEnumerator<string>, IEnumerator, IDisposable
{
	private readonly IEnumerator<uint> _enumerator;

	object IEnumerator.Current => null;

	public string Current => null;

	public WrapperEnumeratorKeys(IEnumerator<uint> enumerator)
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
