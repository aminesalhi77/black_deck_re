namespace System.Collections.Immutable;

[Nullable(0)]
[NullableContext(1)]
internal static class AllocFreeConcurrentStack
{
	private static readonly Type s_typeOfT; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	private static Stack<RefAsValueType`1<T>> ThreadLocalStack
	{
		private get { } //Length: 644
	}

	private static AllocFreeConcurrentStack`1() { }

	private static Stack<RefAsValueType`1<T>> get_ThreadLocalStack() { }

	public static void TryAdd(T item) { }

	public static bool TryTake(out T item) { }

}

