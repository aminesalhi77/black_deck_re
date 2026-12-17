namespace System.Collections.Generic;

internal class ComparisonComparer : Comparer<T>
{
	private readonly Comparison<T> _comparison; //Field offset: 0x0

	public ComparisonComparer`1(Comparison<T> comparison) { }

	public virtual int Compare(T x, T y) { }

}

