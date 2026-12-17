using System.Threading;

namespace System.Buffers;

internal sealed class DefaultArrayPool<T> : ArrayPool<T>
{
	private sealed class Bucket
	{
		internal readonly int _bufferLength;

		private readonly T[][] _buffers;

		private readonly int _poolId;

		private SpinLock _lock;

		private int _index;

		internal int Id => 0;

		internal Bucket(int bufferLength, int numberOfBuffers, int poolId)
		{
		}

		internal T[] Rent()
		{
			return null;
		}

		internal void Return(T[] array)
		{
		}
	}

	private static T[] s_emptyArray;

	private readonly Bucket[] _buckets;

	private int Id => 0;

	internal DefaultArrayPool()
	{
	}

	internal DefaultArrayPool(int maxArrayLength, int maxArraysPerBucket)
	{
	}

	public override T[] Rent(int minimumLength)
	{
		return null;
	}

	public override void Return(T[] array, bool clearArray = false)
	{
	}
}
