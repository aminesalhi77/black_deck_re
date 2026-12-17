namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public static class EventManager
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public T eventBase; //Field offset: 0x0
		public bool logs; //Field offset: 0x0

		public <>c__DisplayClass8_0`1() { }

		internal void <Dispatch>b__0() { }

	}

	private static readonly Dictionary<Type, List`1<Action`1<IEventBase>>> DataEventMap; //Field offset: 0x0
	private static readonly Dictionary<Type, List`1<Action>> EventMap; //Field offset: 0x8

	private static EventManager() { }

	public static void AddListener(Action<IEventBase> listener) { }

	public static void AddListener(Action listener) { }

	public static void Dispatch(T eventBase, bool logs = true) { }

	private static void GetListeners(T eventBase, ref List<Action`1<IEventBase>>& listeners) { }

	private static void GetListeners(T eventBase, ref List<Action>& listeners) { }

	public static void RemoveListener(Action<IEventBase> listener) { }

	public static void RemoveListener(Action listener) { }

	public static void Reset() { }

}

