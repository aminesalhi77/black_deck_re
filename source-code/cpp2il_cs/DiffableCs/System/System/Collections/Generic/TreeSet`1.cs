namespace System.Collections.Generic;

internal sealed class TreeSet : SortedSet<T>
{

	public TreeSet`1() { }

	public TreeSet`1(IComparer<T> comparer) { }

	public TreeSet`1(SerializationInfo siInfo, StreamingContext context) { }

	internal virtual bool AddIfNotPresent(T item) { }

}

