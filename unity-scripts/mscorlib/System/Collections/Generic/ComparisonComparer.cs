namespace System.Collections.Generic;

[Serializable]
internal class ComparisonComparer<T> : Comparer<T>
{
	private readonly Comparison<T> _comparison;

	public ComparisonComparer(Comparison<T> comparison)
	{
	}

	public override int Compare(T x, T y)
	{
		return 0;
	}
}
