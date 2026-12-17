namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal sealed class DataHandlerArenaLeaderboardInfo : DataHandlerBase<DataRequestArenaLeaderboardInfo, DataResultArenaLeaderboardInfo>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public DataModelArenaPlayer enemyInfo; //Field offset: 0x10
		[Nullable(0)]
		public Func<DataModelArenaPlayer, Boolean> <>9__0; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(DataModelArenaPlayer enemyLeader) { }

	}


	public DataHandlerArenaLeaderboardInfo() { }

	protected virtual bool HandleRequest(DataRequestArenaLeaderboardInfo request, IDataRequestContext context) { }

}

