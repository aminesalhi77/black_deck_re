using System.Runtime.CompilerServices;

namespace System.Buffers;

internal abstract class ArrayPool<T>
{
	private static ArrayPool<T> s_sharedInstance;

	public static ArrayPool<T> Shared
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return null;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static ArrayPool<T> EnsureSharedCreated()
	{
		return null;
	}

	public static ArrayPool<T> Create()
	{
		return null;
	}

	public abstract T[] Rent(int minimumLength);

	public abstract void Return(T[] array, bool clearArray = false);
}
