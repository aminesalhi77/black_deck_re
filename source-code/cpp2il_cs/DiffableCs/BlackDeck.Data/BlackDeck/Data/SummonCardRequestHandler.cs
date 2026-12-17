namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
internal class SummonCardRequestHandler : DataHandlerBase<SummonCardRequest, SummonCardResult>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		[Nullable(0)]
		public SummonCardRequest request; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		[NullableContext(0)]
		internal bool <HandleRequest>b__0(IConfigTutorialStage t) { }

	}


	public SummonCardRequestHandler() { }

	protected virtual bool HandleRequest(SummonCardRequest request, IDataRequestContext context) { }

	private bool SpendChipsAndGems(DataFeatureSummon featureSummon, SummonCardRequest request, IDataRequestContext context, int summonAmount, SourceData source) { }

	private bool SpendGems(DataFeatureSummon featureSummon, SummonCardRequest request, IDataRequestContext context, int summonAmount, SourceData source) { }

	private List<DataModelItem> SummonSimple(DataFeatureLiveOps featureLiveOps, SummonCardRequest request, IDataRequestContext context, List<SummonCardItem> summonItems, List<String> badConfigs, ref bool triggerMission, IGameRandom random, IGameTime time) { }

	private List<DataModelItem> SummonTutorial(SummonCardRequest request, IDataRequestContext context, List<SummonCardItem> summonItems, List<String> badConfigs, IReadOnlyList<IDataLootConfig> tutorialStageResultLoot, ref bool triggerMission, IGameRandom random, IGameTime time) { }

}

