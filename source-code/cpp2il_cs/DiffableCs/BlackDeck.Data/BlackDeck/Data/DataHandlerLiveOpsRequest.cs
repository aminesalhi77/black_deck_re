namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class DataHandlerLiveOpsRequest : DataHandlerBase<DataLiveOpsRequest, DataLiveOpsRequestResult>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DataModelLiveOpsBot, String> <>9__0_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<Int32, Int32> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <GetRandomPoints>b__1_0(int p) { }

		[NullableContext(0)]
		internal string <HandleRequest>b__0_0(DataModelLiveOpsBot x) { }

	}


	public DataHandlerLiveOpsRequest() { }

	private int GetRandomPoints(List<Int32> values, List<Int32> weights, IGameRandom random) { }

	protected virtual bool HandleRequest(DataLiveOpsRequest request, IDataRequestContext context) { }

}

