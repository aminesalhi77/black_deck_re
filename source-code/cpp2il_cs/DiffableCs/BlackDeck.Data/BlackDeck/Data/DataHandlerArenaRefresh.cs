namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerArenaRefresh : DataHandlerBase<DataRequestArenaRefresh, DataResultArenaRefresh>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Converter<IDataModelArenaPlayer, DataModelArenaPlayer> <>9__0_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Comparison<DataModelArenaPlayer> <>9__0_1; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Converter<IDataModelArenaPlayer, DataModelArenaPlayer> <>9__1_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal DataModelArenaPlayer <HandleRequest>b__0_0(IDataModelArenaPlayer l) { }

		internal int <HandleRequest>b__0_1(DataModelArenaPlayer playerFirst, DataModelArenaPlayer playerSecond) { }

		[NullableContext(0)]
		internal DataModelArenaPlayer <UpdateLeaders>b__1_0(IDataModelArenaPlayer l) { }

	}


	public DataHandlerArenaRefresh() { }

	protected virtual bool HandleRequest(DataRequestArenaRefresh request, IDataRequestContext context) { }

	private void UpdateGuildsShortInfo(DataRequestArenaRefresh request, DataRootModelArena playerArena) { }

	private void UpdateLeaders(DataRequestArenaRefresh request, DataPlayer player, DataRootModelArena playerArena) { }

	private void UpdatePosition(DataRequestArenaRefresh request, DataRootModelArena playerArena) { }

}

