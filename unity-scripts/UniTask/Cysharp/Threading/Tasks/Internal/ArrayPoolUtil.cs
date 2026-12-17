using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Cysharp.Threading.Tasks.Internal;

internal static class ArrayPoolUtil
{
	public struct RentArray<T>(T[] array, int length, ArrayPool<T> pool) : IDisposable where T : notnull
	{
		public readonly T[] Array = null;

		public readonly int Length = 0;

		private ArrayPool<T> pool = null;

		public void Dispose()
		{
		}

		public void DisposeManually(bool clearArray)
		{
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static void EnsureCapacity<T>(ref T[] array, int index, ArrayPool<T> pool) where T : notnull
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void EnsureCapacityCore<T>(ref T[] array, int index, ArrayPool<T> pool) where T : notnull
	{
	}

	public static RentArray<T> Materialize<T>(IEnumerable<T> source) where T : notnull
	{
		return default;
	}
}
