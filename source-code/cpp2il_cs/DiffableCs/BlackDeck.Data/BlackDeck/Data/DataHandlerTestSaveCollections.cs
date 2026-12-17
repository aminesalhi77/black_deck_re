namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerTestSaveCollections : DataHandlerAsyncBase<DataRequestTestSaveCollections, DataResultTestSaveCollections>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, String> <>9__0_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, String>, Collection> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <HandleRequest>b__0_0(KeyValuePair<String, String> pair) { }

		[NullableContext(0)]
		internal Collection <HandleRequest>b__0_1(KeyValuePair<String, String> pair) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(0)]
		public DataModelCard inputAllCard; //Field offset: 0x10

		public <>c__DisplayClass5_0() { }

		[NullableContext(0)]
		internal bool <CompareCards>b__0(DataModelCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public DataModelCard inputAllCard; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		[NullableContext(0)]
		internal bool <CompareGods>b__0(DataModelCard c) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		[Nullable(0)]
		public IDataModelTrait inputTrait; //Field offset: 0x10

		public <>c__DisplayClass9_0() { }

		[NullableContext(0)]
		internal bool <CompareTraits>b__0(IDataModelTrait t) { }

	}

	[CompilerGenerated]
	private struct <HandleRequest>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public IDataRequestContext context; //Field offset: 0x20
		[Nullable(0)]
		public DataRequestTestSaveCollections request; //Field offset: 0x28
		public CancellationToken token; //Field offset: 0x30
		[Nullable(0)]
		public DataHandlerTestSaveCollections <>4__this; //Field offset: 0x38
		[Nullable(0)]
		private DataPlayer <playerData>5__2; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 0, 1, 1, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"request", "collectionsJson"})]
		private Enumerator<ValueTuple<IDataRequest, Dictionary`2<String, String>>> <>7__wrap2; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1, 1})]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"request", "collectionsJson"})]
		private ValueTuple<IDataRequest, Dictionary`2<String, String>> <requestData>5__4; //Field offset: 0x68
		private Awaiter <>u__1; //Field offset: 0x78

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public DataHandlerTestSaveCollections() { }

	private void CompareArena(IReadOnlyDictionary<String, Collection> inputCollections, IReadOnlyDictionary<String, Collection> playerCollections, string requestId) { }

	private void CompareCards(IReadOnlyDictionary<String, Collection> inputCollections, IReadOnlyDictionary<String, Collection> playerCollections, string requestId) { }

	private void CompareEquipments(IReadOnlyDictionary<String, Collection> inputCollections, IReadOnlyDictionary<String, Collection> playerCollections, string requestId) { }

	private void CompareGods(IReadOnlyDictionary<String, Collection> inputCollections, IReadOnlyDictionary<String, Collection> playerCollections, string requestId) { }

	private void CompareMissions(IReadOnlyDictionary<String, Collection> inputCollections, IReadOnlyDictionary<String, Collection> playerCollections, string requestId) { }

	private void CompareResources(IReadOnlyDictionary<String, Collection> inputCollections, IReadOnlyDictionary<String, Collection> playerCollections, string requestId) { }

	private void CompareStatistics(IReadOnlyDictionary<String, Collection> inputCollections, IReadOnlyDictionary<String, Collection> playerCollections, string requestId) { }

	private void CompareTimers(IReadOnlyDictionary<String, Collection> inputCollections, IReadOnlyDictionary<String, Collection> playerCollections, string requestId) { }

	private void CompareTraits(IReadOnlyDictionary<String, Collection> inputCollections, IReadOnlyDictionary<String, Collection> playerCollections, string requestId) { }

	private void DispatchEvents(IDataRequest request) { }

	private T GetData(Collection collection, string key) { }

	[AsyncStateMachine(typeof(<HandleRequest>d__0))]
	protected virtual UniTask<Boolean> HandleRequest(DataRequestTestSaveCollections request, IDataRequestContext context, CancellationToken token) { }

}

