using System.Collections.Generic;

namespace BlackDeck.Data;

internal class DataHandlerGodsSummon : DataHandlerBase<DataRequestGodsSummon, DataResultGodsSummon>
{
	protected override bool HandleRequest(DataRequestGodsSummon request, IDataRequestContext context)
	{
		return false;
	}

	private void SetupTutorial(DataRequestGodsSummon request, IDataRequestContext context, List<DataModelItem> rewards, List<ISummonItem> summonItems, IGameRandom random, IGameTime time)
	{
	}

	private void AddItemTutorial(List<IConfigCard> cards, int count, List<DataModelItem> rewards, List<ISummonItem> summonItems, IDataRequestContext context, IGameRandom random)
	{
	}

	private ISummonItem GetNextSummonShards(IDataRequestContext context, IReadOnlyList<string> topPowerIds, IReadOnlyList<ISummonItem> previousItems, IGameRandom random, IGameTime time)
	{
		return null;
	}

	private SummonGodShardItem GenerateGodShardItem(IDataRequestContext context, IConfigCard configCard, int receivedAmount, IReadOnlyList<ISummonItem> previousItems)
	{
		return null;
	}

	private bool IsMaxPromote(IDataRequestContext context, DataModelCard? card, IReadOnlyList<ISummonItem> items)
	{
		return false;
	}

	private int GetRandomAmountFromItem(IDataRequestContext context, IConfigGodsSummonItem randomItem, int allShardAmount, IGameRandom random)
	{
		return 0;
	}

	private int GetShardAmount(IDataRequestContext context, string itemId, IReadOnlyList<ISummonItem> items)
	{
		return 0;
	}

	public int GetUnlockPrice(IConfig config, string cardName)
	{
		return 0;
	}

	private int GetUpgradePrice(IConfig config, ConfigEnums.CardTypes cardType, int rank)
	{
		return 0;
	}

	private int GetAllUpgradePrice(IDataRequestContext context, ConfigEnums.CardTypes cardType, int rank)
	{
		return 0;
	}
}
