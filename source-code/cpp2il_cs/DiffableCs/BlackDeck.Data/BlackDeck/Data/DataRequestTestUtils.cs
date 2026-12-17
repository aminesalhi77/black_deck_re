namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public static class DataRequestTestUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<RequestResultHashData> <>9__12_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Assembly, IEnumerable`1<Type>> <>9__12_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <LoadRequests>b__12_0(RequestResultHashData a, RequestResultHashData b) { }

		[NullableContext(0)]
		internal IEnumerable<Type> <LoadRequests>b__12_1(Assembly a) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public RequestResultHashData requestData; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		[NullableContext(0)]
		internal bool <LoadRequests>b__2(Type t) { }

	}

	[CompilerGenerated]
	private struct <LoadCollections>d__11 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1})]
		public AsyncUniTaskMethodBuilder<Dictionary`2<String, String>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public IReadOnlyDictionary<String, Collection> localCollections; //Field offset: 0x20
		[Nullable(0)]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <LoadRequests>d__12 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 0, 1, 1, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"request", "collectionsJson"})]
		public AsyncUniTaskMethodBuilder<List`1<ValueTuple`2<IDataRequest, Dictionary`2<String, String>>>> <>t__builder; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private List<RequestResultHashData> <requestsData>5__2; //Field offset: 0x20
		[Nullable(0)]
		private String[] <>7__wrap2; //Field offset: 0x28
		private int <>7__wrap3; //Field offset: 0x30
		[Nullable(0)]
		private string <filePath>5__5; //Field offset: 0x38
		[Nullable(0)]
		private TaskAwaiter<String> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SaveRequestResult>d__10 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDataRequest request; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public IReadOnlyDictionary<String, Collection> collections; //Field offset: 0x20
		private TaskAwaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	private class CollectionsData
	{
		[Nullable(1)]
		public Dictionary<String, String> CollectionsJson; //Field offset: 0x10

		public CollectionsData() { }

	}

	[Nullable(0)]
	private class RequestResultHashData
	{
		public int Index; //Field offset: 0x10
		public string TypeName; //Field offset: 0x18
		public string TypeAssembly; //Field offset: 0x20
		public string Request; //Field offset: 0x28
		public Dictionary<String, String> CollectionsJson; //Field offset: 0x30

		public RequestResultHashData() { }

	}

	private static readonly string PathApplication; //Field offset: 0x0
	private static readonly string PathSave; //Field offset: 0x8
	private static readonly string PathSaveData; //Field offset: 0x10
	private static readonly string PathSaveRequests; //Field offset: 0x18
	private static readonly string InitCollectionsName; //Field offset: 0x20
	private static int _counter; //Field offset: 0x28
	private static readonly List<Type> ExceptRequestTypes; //Field offset: 0x30

	private static DataRequestTestUtils() { }

	[AsyncStateMachine(typeof(<LoadCollections>d__11))]
	public static UniTask<Dictionary`2<String, String>> LoadCollections(IReadOnlyDictionary<String, Collection> localCollections) { }

	[AsyncStateMachine(typeof(<LoadRequests>d__12))]
	public static UniTask<List`1<ValueTuple`2<IDataRequest, Dictionary`2<String, String>>>> LoadRequests() { }

	internal static void SaveCollections(IReadOnlyDictionary<String, Collection> collections) { }

	[AsyncStateMachine(typeof(<SaveRequestResult>d__10))]
	internal static UniTask SaveRequestResult(IDataRequest request, IReadOnlyDictionary<String, Collection> collections) { }

}

