using System.Collections;
using System.Collections.Generic;

namespace System.Diagnostics;

internal sealed class DiagLinkedList<T> : IEnumerable<T>, IEnumerable
{
	private DiagNode<T> _first;

	private DiagNode<T> _last;

	public DiagLinkedList(IEnumerator<T> e)
	{
	}

	public Enumerator<T> GetEnumerator()
	{
		return default;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
