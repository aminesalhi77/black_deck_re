namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class CheatCompleteDungeonRequestHandler : DataHandlerBase<CheatCompleteDungeonRequest, CheatCompleteDungeonResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public CheatCompleteDungeonRequest request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(IConfigDungeonChapter d) { }

	}


	public CheatCompleteDungeonRequestHandler() { }

	private DataModelProgressDungeonStage GetStage(CampaignStatus status, int wins) { }

	protected virtual bool HandleRequest(CheatCompleteDungeonRequest request, IDataRequestContext context) { }

}

