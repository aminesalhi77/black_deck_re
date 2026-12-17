using System.Collections.Generic;

namespace Spine;

internal class Pool<T> where T : class, new()
{
	public interface IPoolable
	{
		void Reset();
	}

	public readonly int max;

	private readonly Stack<T> freeObjects;

	public int Peak { get; private set; }

	public Pool(int initialCapacity = 16, int max = int.MaxValue)
	{
	}

	public T Obtain()
	{
		return null;
	}

	public void Free(T obj)
	{
	}

	protected void Reset(T obj)
	{
	}
}
