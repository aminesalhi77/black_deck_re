namespace Cysharp.Threading.Tasks.Internal;

[Nullable(0)]
[NullableContext(1)]
internal static class StatePool
{
	private static readonly ConcurrentQueue<StateTuple`3<T1, T2, T3>> queue; //Field offset: 0x0

	private static StatePool`3() { }

	public static StateTuple<T1, T2, T3> Create(T1 item1, T2 item2, T3 item3) { }

	public static void Return(StateTuple<T1, T2, T3> tuple) { }

}

