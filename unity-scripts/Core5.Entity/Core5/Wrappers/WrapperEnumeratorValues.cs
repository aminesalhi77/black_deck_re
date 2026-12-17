using System;
using System.Collections;
using System.Collections.Generic;

namespace Core5.Wrappers;

internal sealed class WrapperEnumeratorValues : IEnumerator<object>, IEnumerator, IDisposable
{
	private readonly IEnumerator<Value> _list;

	public object? Current => null;

	public WrapperEnumeratorValues(IEnumerator<Value> list)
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
