namespace Sentry.Internal;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
internal class ThreadsafeCounterDictionary : IReadOnlyDictionary<TKey, Int32>, IEnumerable<KeyValuePair`2<TKey, Int32>>, IEnumerable, IReadOnlyCollection<KeyValuePair`2<TKey, Int32>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<TKey> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<TKey, CounterItem<TKey>>, TKey> <>9__5_0; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<TKey, CounterItem<TKey>>, Int32> <>9__5_1; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<TKey, CounterItem<TKey>>, KeyValuePair`2<TKey, Int32>> <>9__6_0; //Field offset: 0x0
		[Nullable(0)]
		public static Func<CounterItem<TKey>, Int32> <>9__17_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <get_Values>b__17_0(CounterItem<TKey> x) { }

		[NullableContext(0)]
		internal KeyValuePair<TKey, Int32> <GetEnumerator>b__6_0(KeyValuePair<TKey, CounterItem<TKey>> x) { }

		[NullableContext(0)]
		internal TKey <ReadAllAndReset>b__5_0(KeyValuePair<TKey, CounterItem<TKey>> x) { }

		[NullableContext(0)]
		internal int <ReadAllAndReset>b__5_1(KeyValuePair<TKey, CounterItem<TKey>> x) { }

	}

	[NullableContext(0)]
	private class CounterItem
	{
		private int _value; //Field offset: 0x0

		public int Value
		{
			 get { } //Length: 8
		}

		public CounterItem() { }

		public void Add(int quantity) { }

		public int get_Value() { }

		public int ReadAndReset() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 1, 0})]
	private readonly ConcurrentDictionary<TKey, CounterItem<TKey>> _items; //Field offset: 0x0

	public override int Count
	{
		 get { } //Length: 36
	}

	public override int Item
	{
		 get { } //Length: 72
	}

	public override IEnumerable<TKey> Keys
	{
		 get { } //Length: 36
	}

	public override IEnumerable<Int32> Values
	{
		 get { } //Length: 372
	}

	public ThreadsafeCounterDictionary`1() { }

	public void Add(TKey key, int quantity) { }

	public override bool ContainsKey(TKey key) { }

	public override int get_Count() { }

	public override int get_Item(TKey key) { }

	public override IEnumerable<TKey> get_Keys() { }

	public override IEnumerable<Int32> get_Values() { }

	public override IEnumerator<KeyValuePair`2<TKey, Int32>> GetEnumerator() { }

	public IReadOnlyDictionary<TKey, Int32> ReadAllAndReset() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public override bool TryGetValue(TKey key, out int value) { }

}

