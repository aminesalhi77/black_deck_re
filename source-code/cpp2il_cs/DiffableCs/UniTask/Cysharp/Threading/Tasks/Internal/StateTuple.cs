namespace Cysharp.Threading.Tasks.Internal;

[Nullable(0)]
[NullableContext(1)]
internal static class StateTuple
{

	public static StateTuple<T1> Create(T1 item1) { }

	public static StateTuple<T1, T2> Create(T1 item1, T2 item2) { }

	public static StateTuple<T1, T2, T3> Create(T1 item1, T2 item2, T3 item3) { }

}

