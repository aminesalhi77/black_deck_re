using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace Cysharp.Threading.Tasks.Internal;

internal static class StatePool<T1> where T1 : notnull
{
	private static readonly ConcurrentQueue<StateTuple<T1>> queue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static StateTuple<T1> Create(T1 item1)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Return(StateTuple<T1> tuple)
	{
	}
}
internal static class StatePool<T1, T2> where T1 : notnull where T2 : notnull
{
	private static readonly ConcurrentQueue<StateTuple<T1, T2>> queue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static StateTuple<T1, T2> Create(T1 item1, T2 item2)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Return(StateTuple<T1, T2> tuple)
	{
	}
}
internal static class StatePool<T1, T2, T3> where T1 : notnull where T2 : notnull where T3 : notnull
{
	private static readonly ConcurrentQueue<StateTuple<T1, T2, T3>> queue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static StateTuple<T1, T2, T3> Create(T1 item1, T2 item2, T3 item3)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Return(StateTuple<T1, T2, T3> tuple)
	{
	}
}
