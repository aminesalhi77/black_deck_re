using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace System.Diagnostics;

internal struct Enumerator<T>(DiagNode<T> head) : IEnumerator<T>, IEnumerator, IDisposable
{
	private DiagNode<T> _nextNode = null;

	[MaybeNull]
	[AllowNull]
	private T _currentItem = default;

	public T Current => default;

	object IEnumerator.Current => null;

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
