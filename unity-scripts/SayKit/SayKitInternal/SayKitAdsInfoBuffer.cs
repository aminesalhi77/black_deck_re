using System.Collections;
using System.Collections.Generic;

namespace SayKitInternal;

public class SayKitAdsInfoBuffer<T> : IEnumerable<T>, IEnumerable where T : notnull
{
	private readonly Queue<T> _queue;

	private readonly int _maxCount;

	public SayKitAdsInfoBuffer(int maxCount)
	{
	}

	public void Add(T item)
	{
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
