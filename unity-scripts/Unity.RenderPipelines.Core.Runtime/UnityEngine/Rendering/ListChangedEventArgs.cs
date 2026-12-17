using System;

namespace UnityEngine.Rendering;

public sealed class ListChangedEventArgs<T> : EventArgs where T : notnull
{
	public readonly int index;

	public readonly T item;

	public ListChangedEventArgs(int index, T item)
	{
	}
}
