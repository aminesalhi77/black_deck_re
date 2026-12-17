using System.Collections.Generic;

namespace BlackDeck.Data;

internal class SummonCardRequestHandler : DataHandlerBase<SummonCardRequest, SummonCardResult>
{
	protected override bool HandleRequest(SummonCardRequest request, IDataRequestContext context)
	{
		return false;
	}

	private bool SpendChipsAndGems(DataFeatureSummon featureSummon, SummonCardRequest request, IDataRequestContext context, int summonAmount, SourceData source)
	{
		return false;
	}

	private bool SpendGems(DataFeatureSummon featureSummon, SummonCardRequest request, IDataRequestContext context, int summonAmount, SourceData source)
	{
		return false;
	}

	private List<DataModelItem> SummonTutorial(SummonCardRequest request, IDataRequestContext context, List<SummonCardItem> summonItems, List<string> badConfigs, IReadOnlyList<IDataLootConfig> tutorialStageResultLoot, ref bool triggerMission, IGameRandom random, IGameTime time)
	{
		return null;
	}

	private List<DataModelItem> SummonSimple(DataFeatureLiveOps featureLiveOps, SummonCardRequest request, IDataRequestContext context, List<SummonCardItem> summonItems, List<string> badConfigs, ref bool triggerMission, IGameRandom random, IGameTime time)
	{
		return null;
	}
}
